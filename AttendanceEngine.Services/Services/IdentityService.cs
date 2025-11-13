using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using AttendanceEngine.DataService.Data;
using AttendanceEngine.Entities.DbSet.Identity;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Services.Services;

public class IdentityService(IUnitOfWork unitOfWork, IHttpClientFactory httpClientFactory) : IIdentityService
{
    private const double MatchThreshold = 1.0;
    private const string StudentNotFoundMessage = "Student not found.";
    private const string StudentIdentityMissingMessage = "Student has no identity profile.";
    private const string FaceServiceFailedMessage = "Failed to process image.";
    private const string IdentityCreationFailedMessage = "Failed to create identity.";
    private const string IdentityConfirmationFailedMessage = "Failed to confirm identity.";
    private const string IdentityMismatchMessage = "Faces do not match.";

    public async Task<ServiceResult<string>> ConfirmIdentity(string username, IFormFile file)
    {
        var student = await unitOfWork.Students.Table
            .Where(s => s.Username == username)
            .Include(u => u.Identity)
            .FirstOrDefaultAsync();

        if (student is null)
            return ServiceResult<string>.NotFound(StudentNotFoundMessage);

        var savedEmbeddings = student.Identity?.Embeddings;
        if (savedEmbeddings is null)
            return ServiceResult<string>.ValidationError(StudentIdentityMissingMessage);

        var embeddingResult = await GetEmbeddingFromFaceServiceAsync(file);
        if (!embeddingResult.Success || embeddingResult.Data is null)
            return ServiceResult<string>.Fail(
                embeddingResult.Error ?? FaceServiceFailedMessage,
                ResolveStatusCode(embeddingResult));

        var distance = embeddingResult.Data
            .Zip(savedEmbeddings, (a, b) => Math.Abs(a - b))
            .Average();

        if (distance >= MatchThreshold)
            return ServiceResult<string>.ValidationError($"{IdentityMismatchMessage} Distance: {FormatDistance(distance)}");

        await unitOfWork.Identifications.Add(new Identification
        {
            Id = Guid.NewGuid(),
            Student = student,
            AverageDistance = distance,
            IdentifiedAt = DateTime.UtcNow
        });

        var commitResult = await unitOfWork.CommitAsync();
        return commitResult
            ? ServiceResult<string>.Ok($"Identity confirmed. Distance: {FormatDistance(distance)}")
            : ServiceResult<string>.Internal(IdentityConfirmationFailedMessage);
    }

    public async Task<ServiceResult<string>> CreateIdentity(string username, IFormFile file)
    {
        var student = await unitOfWork.Students.Table
            .Where(s => s.Username == username)
            .Include(u => u.Identity)
            .FirstOrDefaultAsync();

        if (student is null)
            return ServiceResult<string>.NotFound(StudentNotFoundMessage);

        var embeddingResult = await GetEmbeddingFromFaceServiceAsync(file);
        if (!embeddingResult.Success || embeddingResult.Data is null)
            return ServiceResult<string>.Fail(
                embeddingResult.Error ?? FaceServiceFailedMessage,
                ResolveStatusCode(embeddingResult));

        var embeddings = embeddingResult.Data;

        if (student.Identity is null)
        {
            student.Identity = new Identity
            {
                Embeddings = embeddings
            };
        }
        else student.Identity.Embeddings = embeddings;
        
        await unitOfWork.Students.Update(student);
        var commitResult = await unitOfWork.CommitAsync();

        return commitResult
            ? ServiceResult<string>.Created("Identity created successfully.")
            : ServiceResult<string>.Internal(IdentityCreationFailedMessage);
    }

    private async Task<ServiceResult<float[]>> GetEmbeddingFromFaceServiceAsync(IFormFile image)
    {
        var client = httpClientFactory.CreateClient("FaceService");

        using var content = new MultipartFormDataContent();
        using var imageStream = image.OpenReadStream();
        using var streamContent = new StreamContent(imageStream);

        streamContent.Headers.ContentType = new MediaTypeHeaderValue(image.ContentType);
        content.Add(streamContent, "image_file", image.FileName);

        HttpResponseMessage response;
        try
        {
            response = await client.PostAsync("faces/api/extract", content);
        }
        catch (Exception ex)
        {
            return ServiceResult<float[]>.Internal($"{FaceServiceFailedMessage} {ex.Message}");
        }

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            return ServiceResult<float[]>.Fail(
                $"{FaceServiceFailedMessage} ({response.StatusCode}). {errorContent}",
                response.StatusCode);
        }

        var jsonResponse = await response.Content.ReadAsStringAsync();
        var embeddingResponse = JsonSerializer.Deserialize<EmbeddingResponse>(jsonResponse);

        if (embeddingResponse?.embeddings is not { Length: > 0 })
            return ServiceResult<float[]>.Internal(FaceServiceFailedMessage);

        return ServiceResult<float[]>.Ok(embeddingResponse.embeddings[0]);
    }

    private static HttpStatusCode ResolveStatusCode<T>(ServiceResult<T> result) =>
        result.StatusCode == default ? HttpStatusCode.InternalServerError : result.StatusCode;

    private static string FormatDistance(double distance) => distance.ToString("F4");

    private class EmbeddingResponse
    {
        public required float[][] embeddings { get; set; }
    }
}