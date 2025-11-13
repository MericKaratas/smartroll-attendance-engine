using System.Net;
using AttendanceEngine.DataService.Data;
using AttendanceEngine.Entities.DbSet.Academic;
using AttendanceEngine.Entities.DbSet.Device;
using AttendanceEngine.Services.Dtos.Broadcast;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Services.Services;

public class BroadcastService(IUnitOfWork unitOfWork) : IBroadcastService
{
    public async Task<ServiceResult<BroadcastResponseDto>> generateBroadcast(BroadcastCreateDto dto)
    {
        var broadcaster = await unitOfWork.Broadcasters.Table
            .FirstOrDefaultAsync(b => b.MacAddress == dto.MacAddress);
        
        if (broadcaster is null) return ServiceResult<BroadcastResponseDto>.Fail("Broadcaster is not registered.", HttpStatusCode.BadRequest);
        
        var broadcast = new Broadcast
        {
            Id = Guid.NewGuid(),
            Key = Guid.NewGuid().ToString(),
            Device = broadcaster,
            Timestamp = DateTime.UtcNow
        };

        broadcaster.Broadcasts.Add(broadcast);

        var result = await unitOfWork.CommitAsync();

        var response = new BroadcastResponseDto(broadcast.Key, 1000);
        return result
            ? ServiceResult<BroadcastResponseDto>.Ok(response) 
            : ServiceResult<BroadcastResponseDto>.Internal("Failed to generate broadcast.");
    }

    public async Task<ServiceResult<bool>> validateBroadcasts(string username, BroadcastValidateDto dto)
    {
        if (dto.Broadcasts.Length == 0)
            return ServiceResult<bool>.Fail("Broadcaster is not registered.", HttpStatusCode.BadRequest);
        
        var student = await unitOfWork.Students.GetByKey(username);

        if (student is null) return ServiceResult<bool>.Fail("Student not found.", HttpStatusCode.NotFound);
        
        var activeCourseIds = student.Courses.Select(c => c.Id).ToList();
        var now = DateTime.UtcNow;

        var currentSession = await unitOfWork.Sessions.Table
            .Include(s => s.Classroom)
            .Include(s => s.Course)
            .Where(s =>
                s.Cancellation == null &&
                s.StartTime <= now &&
                s.EndTime >= now &&
                activeCourseIds.Contains(s.Course.Id))
            .OrderBy(s => s.StartTime)
            .FirstOrDefaultAsync();

        if(currentSession is null) return ServiceResult<bool>.Fail("No active sessions found.", HttpStatusCode.PreconditionFailed);

        var macAddresses = dto.Broadcasts
            .Where(b => !string.IsNullOrWhiteSpace(b.MacAddress))
            .Select(b => b.MacAddress.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (macAddresses.Length == 0)
        {
            return ServiceResult<bool>.Fail("No valid MAC addresses were provided.", HttpStatusCode.BadRequest);
        }

        var broadcasters = await unitOfWork.Broadcasters.Table
            .Include(b => b.Classroom)
            .Where(b => macAddresses.Contains(b.MacAddress))
            .ToListAsync();

        var broadcastersByMac = broadcasters.ToDictionary(
            b => b.MacAddress,
            StringComparer.OrdinalIgnoreCase);

        var classroomAggregates = new Dictionary<Guid, (Classroom? classroom, double sumWeighted, double sumWeights)>();

        foreach (var detected in dto.Broadcasts)
        {
            if (!broadcastersByMac.TryGetValue(detected.MacAddress, out var broadcaster)) continue;

            var classroomKey = broadcaster.Classroom?.Id ?? Guid.Empty;
            var classroomInfo = broadcaster.Classroom;

            var weight = 1d;
            var weightedValue = detected.Strength * weight;

            if (classroomAggregates.TryGetValue(classroomKey, out var aggregate))
            {
                aggregate.sumWeighted += weightedValue;
                aggregate.sumWeights += weight;
                classroomAggregates[classroomKey] = (aggregate.classroom, aggregate.sumWeighted, aggregate.sumWeights);
            }
            else classroomAggregates[classroomKey] = (classroomInfo, weightedValue, weight);
            
        }

        if (classroomAggregates.Count == 0) return ServiceResult<bool>.Fail("No classrooms are associated with the detected broadcasters.", HttpStatusCode.NotFound);
        
        var winningBucket = classroomAggregates
            .Select(pair => new
            {
                pair.Value.classroom,
                WeightedAverage = pair.Value.sumWeighted / pair.Value.sumWeights
            })
            .OrderByDescending(entry => entry.WeightedAverage)
            .ThenByDescending(entry => entry.classroom is not null ? 1 : 0)
            .First();

        if (winningBucket.classroom is null)
        {
            return ServiceResult<bool>.Fail(
                "Highest weighted signal does not map to a classroom.",
                HttpStatusCode.PreconditionFailed);
        }

        var detection = new Detection
        {
            Id = Guid.NewGuid(),
            Student = student,
            Classroom = winningBucket.classroom,
            DetectedAt = DateTime.UtcNow
        };

        await unitOfWork.Detections.Add(detection);
        await unitOfWork.CommitAsync();
        
        if(detection.Classroom.Id == currentSession.Classroom.Id) return ServiceResult<bool>.Ok(true);
        return ServiceResult<bool>.Fail("Detected classroom does not match current session.", HttpStatusCode.PreconditionFailed);
    }
}