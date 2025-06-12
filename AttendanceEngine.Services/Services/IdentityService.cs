using System.Net.Http.Headers;
using System.Text.Json;
using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Identity;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Services.Services;

public class IdentityService(IUnitOfWork unitOfWork, IHttpClientFactory httpClientFactory) : IIdentityService
{
    public async Task<(bool Status, string Message)> ConfirmIdentity(string username, IFormFile file)
    {
        var student = await unitOfWork.Students.Table
            .Where(s => s.Username == username)
            .Include(u => u.Identity)
            .FirstOrDefaultAsync();
        
        if(student == null) return (false, "Student not found");
        
        var savedEmbeddings = student.Identity?.Embeddings;
        
        if(savedEmbeddings == null) return (false, "Student has no identity");
        
        var response = await GetImageEmbeddingsFromMicroservice(file);
        if (response == null)
            return (false, "Failed to process image");
        
        var embeddings = response.embeddings[0];
        
        var distance = embeddings.Zip(savedEmbeddings, (a, b) => Math.Abs(a - b)).Average();

        if (distance < 1.0)
        {
            await unitOfWork.Identifications.Add(new Identification
            {
                Id = Guid.NewGuid(),
                Student = student,
                distance = distance,
                IdentifiedAt = DateTime.UtcNow
            });

            var result = await unitOfWork.CommitAsync();
            return result ? (true, "Identity confirmed: " + distance) : (false, "Failed to confirm identity");
        }
        return (false, "Faces do not match: " + distance);
    }

    public async Task<(bool Status, string Message)> CreateIdentity(string username, IFormFile file)
    {
        var student = await unitOfWork.Students.Table
            .Where(s => s.Username == username)
            .Include(u => u.Identity)
            .FirstOrDefaultAsync();
        
        if(student == null) return (false, "Student not found");
        
        var response = await GetImageEmbeddingsFromMicroservice(file);
        if (response == null)
            return (false, "Failed to process image");
        
        var embeddings = response.embeddings;
        
        student.Identity = new Identity
        {
            Embeddings = embeddings[0]
        };
        
        await unitOfWork.Students.Update(student);
        var result = await unitOfWork.CommitAsync();
        
        return result ? (true, "Identity created successfully") : (false, "Failed to create identity");
    }
    
    private async Task<EmbeddingResponse?> GetImageEmbeddingsFromMicroservice(IFormFile image)
    {
        var client = httpClientFactory.CreateClient("FaceService");
    
        using var content = new MultipartFormDataContent();
        
        using var imageStream = image.OpenReadStream();
        using var streamContent = new StreamContent(imageStream);
        
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(image.ContentType);
    
        content.Add(streamContent, "image_file", image.FileName);
    
        var response = await client.PostAsync("faces/api/extract", content);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine(errorContent);
            return null;
        }

        var jsonResponse = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<EmbeddingResponse>(jsonResponse);

    }
    
    private class EmbeddingResponse
    {
        public required float[][] embeddings { get; set; }
    }
}