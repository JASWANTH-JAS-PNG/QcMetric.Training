using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Common.Interfaces;

/// <summary>
/// Repository interface for Classroom operations
/// </summary>
public interface IClassroomRepository
{
    // Write Operations (EF Core)
    Task<Classroom> CreateAsync(Classroom classroom, CancellationToken cancellationToken = default);
    Task<Classroom> UpdateAsync(Classroom classroom, CancellationToken cancellationToken = default);
    Task<bool> SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Classroom?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    // Read Operations (Dapper)
    Task<ClassroomDto?> GetByIdDtoAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<ClassroomListDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<ClassroomListDto>> SearchAsync(string? searchTerm, string? status, string? category, string? department, CancellationToken cancellationToken = default);
    Task<(List<ClassroomListDto> Items, int TotalCount)> GetPaginatedAsync(int pageIndex, int pageSize, string? searchTerm, string? status, string? category, string? department, string? sortBy, string? sortDirection, CancellationToken cancellationToken = default);
    Task<ClassroomSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
    Task<List<ClassroomSessionDto>> GetSessionsByClassroomIdAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task<List<ClassroomTrainerDto>> GetTrainersByClassroomIdAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task<List<ClassroomParticipantDto>> GetSessionParticipantsAsync(Guid classroomId, Guid sessionId, CancellationToken cancellationToken = default);
    Task<ClassroomSession?> GetSessionByIdAsync(Guid sessionId, CancellationToken cancellationToken = default);
    Task<ClassroomSessionParticipant?> GetParticipantByIdAsync(Guid participantId, CancellationToken cancellationToken = default);
    Task<bool> IsTrainingUsedInClassroom(Guid trainingId, CancellationToken cancellationToken = default);
}
