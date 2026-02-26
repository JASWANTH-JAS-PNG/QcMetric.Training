using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Classroom operations
/// Uses EF Core for write operations and Dapper for read operations
/// </summary>
public class ClassroomRepository : IClassroomRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ITenantConnectionResolver _connectionResolver;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<ClassroomRepository> _logger;

    public ClassroomRepository(
        ApplicationDbContext context,
        ITenantConnectionResolver connectionResolver,
        ITenantContext tenantContext,
        ILogger<ClassroomRepository> logger)
    {
        _context = context;
        _connectionResolver = connectionResolver;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    #region Write Operations (EF Core)

    public async Task<Classroom> CreateAsync(Classroom classroom, CancellationToken cancellationToken = default)
    {
        _context.Classrooms.Add(classroom);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created classroom {ClassroomId} for training {TrainingId}", classroom.Id, classroom.TrainingId);
        return classroom;
    }

    public async Task<Classroom> UpdateAsync(Classroom classroom, CancellationToken cancellationToken = default)
    {
        _context.Classrooms.Update(classroom);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Updated classroom {ClassroomId}", classroom.Id);
        return classroom;
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var classroom = await _context.Classrooms.FindAsync(new object[] { id }, cancellationToken);
        if (classroom == null) return false;

        classroom.IsDeleted = true;
        classroom.DeletedAt = DateTime.UtcNow;
        classroom.DeletedBy = _tenantContext.UserId ?? "System";

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Soft deleted classroom {ClassroomId}", id);
        return true;
    }

    public async Task<Classroom?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Classrooms
            .Include(c => c.ClassroomTrainers)
            .Include(c => c.Sessions)
                .ThenInclude(s => s.Participants)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Classrooms.AnyAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<ClassroomSession?> GetSessionByIdAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ClassroomSession>()
            .Include(s => s.Participants)
            .FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);
    }

    public async Task<ClassroomSessionParticipant?> GetParticipantByIdAsync(Guid participantId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ClassroomSessionParticipant>()
            .FirstOrDefaultAsync(p => p.Id == participantId, cancellationToken);
    }

    #endregion

    #region Read Operations (Dapper)

    public async Task<ClassroomDto?> GetByIdDtoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                c.Id, c.TrainingId, c.TrainingTitle, c.TrainingCode, c.Description,
                c.Category, c.Department, c.Status, c.TotalCapacity, c.TotalAttendees,
                c.StartDate, c.EndDate, c.Notes,
                c.CreatedAt, c.CreatedBy, c.UpdatedAt, c.UpdatedBy
            FROM tpl_Classrooms c
            WHERE c.Id = @Id AND c.TenantId = @TenantId AND c.IsDeleted = 0";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        var classroom = await connection.QueryFirstOrDefaultAsync<ClassroomDto>(sql, new
        {
            Id = id,
            TenantId = _tenantContext.TenantId
        });

        if (classroom != null)
        {
            // Load trainers
            classroom.Trainers = await GetTrainersByClassroomIdAsync(id, cancellationToken);

            // Load sessions
            classroom.Sessions = await GetSessionsByClassroomIdAsync(id, cancellationToken);

            // Calculate capacity utilization
            if (classroom.TotalCapacity > 0)
            {
                classroom.CapacityUtilization = (decimal)classroom.TotalAttendees / classroom.TotalCapacity * 100;
            }

            // Set display values
            classroom.StatusDisplay = classroom.Status;
        }

        return classroom;
    }

    public async Task<List<ClassroomListDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                c.Id, c.TrainingTitle, c.TrainingCode, c.Description,
                c.Status, c.StartDate, c.EndDate, c.Category, c.Department,
                c.TotalAttendees, c.TotalCapacity,
                (SELECT COUNT(*) FROM tpl_ClassroomSessions WHERE ClassroomId = c.Id AND IsDeleted = 0) as SessionCount,
                STUFF((SELECT ', ' + TrainerName 
                       FROM tpl_ClassroomTrainers 
                       WHERE ClassroomId = c.Id AND IsActive = 1 AND IsDeleted = 0
                       FOR XML PATH('')), 1, 2, '') as TrainerNames
            FROM tpl_Classrooms c
            WHERE c.TenantId = @TenantId AND c.IsDeleted = 0
            ORDER BY c.CreatedAt DESC";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        var classrooms = (await connection.QueryAsync<ClassroomListDto>(sql, new
        {
            TenantId = _tenantContext.TenantId
        })).ToList();

        foreach (var classroom in classrooms)
        {
            classroom.StatusDisplay = classroom.Status;
            if (classroom.TotalCapacity > 0)
            {
                classroom.CapacityUtilization = (decimal)classroom.TotalAttendees / classroom.TotalCapacity * 100;
            }
        }

        return classrooms;
    }

    public async Task<List<ClassroomListDto>> SearchAsync(
        string? searchTerm,
        string? status,
        string? category,
        string? department,
        CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                c.Id, c.TrainingTitle, c.TrainingCode, c.Description,
                c.Status, c.StartDate, c.EndDate, c.Category, c.Department,
                c.TotalAttendees, c.TotalCapacity,
                (SELECT COUNT(*) FROM tpl_ClassroomSessions WHERE ClassroomId = c.Id AND IsDeleted = 0) as SessionCount,
                STUFF((SELECT ', ' + TrainerName 
                       FROM tpl_ClassroomTrainers 
                       WHERE ClassroomId = c.Id AND IsActive = 1 AND IsDeleted = 0
                       FOR XML PATH('')), 1, 2, '') as TrainerNames
            FROM tpl_Classrooms c
            WHERE c.TenantId = @TenantId AND c.IsDeleted = 0
                AND (@SearchTerm IS NULL OR c.TrainingTitle LIKE '%' + @SearchTerm + '%' 
                     OR c.TrainingCode LIKE '%' + @SearchTerm + '%')
                AND (@Status IS NULL OR c.Status = @Status)
                AND (@Category IS NULL OR c.Category = @Category)
                AND (@Department IS NULL OR c.Department = @Department)
            ORDER BY c.CreatedAt DESC";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        var classrooms = (await connection.QueryAsync<ClassroomListDto>(sql, new
        {
            TenantId = _tenantContext.TenantId,
            SearchTerm = searchTerm,
            Status = status,
            Category = category,
            Department = department
        })).ToList();

        foreach (var classroom in classrooms)
        {
            classroom.StatusDisplay = classroom.Status;
            if (classroom.TotalCapacity > 0)
            {
                classroom.CapacityUtilization = (decimal)classroom.TotalAttendees / classroom.TotalCapacity * 100;
            }
        }

        return classrooms;
    }

    public async Task<(List<ClassroomListDto> Items, int TotalCount)> GetPaginatedAsync(
        int pageIndex,
        int pageSize,
        string? searchTerm,
        string? status,
        string? category,
        string? department,
        CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                c.Id, c.TrainingTitle, c.TrainingCode, c.Description,
                c.Status, c.StartDate, c.EndDate, c.Category, c.Department,
                c.TotalAttendees, c.TotalCapacity,
                (SELECT COUNT(*) FROM tpl_ClassroomSessions WHERE ClassroomId = c.Id AND IsDeleted = 0) as SessionCount,
                STUFF((SELECT ', ' + TrainerName 
                       FROM tpl_ClassroomTrainers 
                       WHERE ClassroomId = c.Id AND IsActive = 1 AND IsDeleted = 0
                       FOR XML PATH('')), 1, 2, '') as TrainerNames
            FROM tpl_Classrooms c
            WHERE c.TenantId = @TenantId AND c.IsDeleted = 0
                AND (@SearchTerm IS NULL OR c.TrainingTitle LIKE '%' + @SearchTerm + '%' 
                     OR c.TrainingCode LIKE '%' + @SearchTerm + '%')
                AND (@Status IS NULL OR c.Status = @Status)
                AND (@Category IS NULL OR c.Category = @Category)
                AND (@Department IS NULL OR c.Department = @Department)
            ORDER BY c.CreatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

            SELECT COUNT(*)
            FROM tpl_Classrooms c
            WHERE c.TenantId = @TenantId AND c.IsDeleted = 0
                AND (@SearchTerm IS NULL OR c.TrainingTitle LIKE '%' + @SearchTerm + '%' 
                     OR c.TrainingCode LIKE '%' + @SearchTerm + '%')
                AND (@Status IS NULL OR c.Status = @Status)
                AND (@Category IS NULL OR c.Category = @Category)
                AND (@Department IS NULL OR c.Department = @Department);";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        using var multi = await connection.QueryMultipleAsync(sql, new
        {
            TenantId = _tenantContext.TenantId,
            Offset = (pageIndex - 1) * pageSize,
            PageSize = pageSize,
            SearchTerm = searchTerm,
            Status = status,
            Category = category,
            Department = department
        });

        var classrooms = (await multi.ReadAsync<ClassroomListDto>()).ToList();
        var totalCount = await multi.ReadSingleAsync<int>();

        foreach (var classroom in classrooms)
        {
            classroom.StatusDisplay = classroom.Status;
            if (classroom.TotalCapacity > 0)
            {
                classroom.CapacityUtilization = (decimal)classroom.TotalAttendees / classroom.TotalCapacity * 100;
            }
        }

        return (classrooms, totalCount);
    }

    public async Task<ClassroomSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                COUNT(*) as TotalClassrooms,
                SUM(CASE WHEN Status = 'Scheduled' THEN 1 ELSE 0 END) as ScheduledClassrooms,
                SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) as CompletedClassrooms,
                SUM(CASE WHEN Status = 'InProgress' THEN 1 ELSE 0 END) as InProgressClassrooms,
                SUM(CASE WHEN Status = 'Draft' THEN 1 ELSE 0 END) as DraftClassrooms,
                SUM(CASE WHEN Status = 'Cancelled' THEN 1 ELSE 0 END) as CancelledClassrooms
            FROM tpl_Classrooms
            WHERE TenantId = @TenantId AND IsDeleted = 0";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        return await connection.QueryFirstAsync<ClassroomSummaryDto>(sql, new
        {
            TenantId = _tenantContext.TenantId
        });
    }

    public async Task<List<ClassroomSessionDto>> GetSessionsByClassroomIdAsync(Guid classroomId, CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                s.Id, s.ClassroomId, s.SessionName, s.SessionNumber,
                s.PlatformType, s.VirtualLink, s.RoomName, s.RoomCapacity, s.Location,
                s.StartDateTime, s.Duration, s.DurationUnit, s.EndDateTime,
                s.AssignedTrainerId, s.AssignedTrainerName, s.MaxParticipants, s.CurrentParticipants,
                s.AttendanceFinalized, s.AttendanceFinalizedAt, s.AttendanceFinalizedBy
            FROM tpl_ClassroomSessions s
            WHERE s.ClassroomId = @ClassroomId AND s.TenantId = @TenantId AND s.IsDeleted = 0
            ORDER BY s.SessionNumber";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        var sessions = (await connection.QueryAsync<ClassroomSessionDto>(sql, new
        {
            ClassroomId = classroomId,
            TenantId = _tenantContext.TenantId
        })).ToList();

        foreach (var session in sessions)
        {
            session.PlatformTypeDisplay = session.PlatformType;
            session.DurationDisplay = $"{session.Duration} {session.DurationUnit}";

            // Load participants
            var participantSql = @"
                SELECT 
                    p.Id, p.SessionId, p.UserId, p.EmployeeId, p.FullName, p.Department,
                    p.Email, p.AttendanceStatus, p.AssignedAt, p.AssignedBy,
                    p.PreviousSessionId, p.ReassignmentReason, p.ReassignedAt, p.ReassignedBy,
                    p.NotificationSent, p.NotificationSentAt
                FROM tpl_ClassroomSessionParticipants p
                WHERE p.SessionId = @SessionId AND p.TenantId = @TenantId AND p.IsDeleted = 0
                ORDER BY p.FullName";

            session.Participants = (await connection.QueryAsync<ClassroomParticipantDto>(participantSql, new
            {
                SessionId = session.Id,
                TenantId = _tenantContext.TenantId
            })).ToList();

            foreach (var participant in session.Participants)
            {
                participant.AttendanceStatusDisplay = participant.AttendanceStatus;
            }
        }

        return sessions;
    }

    public async Task<List<ClassroomTrainerDto>> GetTrainersByClassroomIdAsync(Guid classroomId, CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                t.Id, t.ClassroomId, t.TrainerId, t.TrainerName, t.TrainerEmail,
                t.IsActive, t.AssignedAt, t.AssignedBy, t.RemovedAt, t.RemovedBy,
                t.RemovalReason, t.SessionsConducted
            FROM tpl_ClassroomTrainers t
            WHERE t.ClassroomId = @ClassroomId AND t.TenantId = @TenantId AND t.IsDeleted = 0
            ORDER BY t.IsActive DESC, t.AssignedAt DESC";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        return (await connection.QueryAsync<ClassroomTrainerDto>(sql, new
        {
            ClassroomId = classroomId,
            TenantId = _tenantContext.TenantId
        })).ToList();
    }

    public async Task<List<ClassroomParticipantDto>> GetSessionParticipantsAsync(Guid classroomId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                p.Id, p.SessionId, p.UserId, p.EmployeeId, p.FullName, 
                p.Department, p.Email, p.AttendanceStatus,
                CASE 
                    WHEN p.AttendanceStatus = 'NotMarked' THEN 'Not Marked'
                    WHEN p.AttendanceStatus = 'Present' THEN 'Present'
                    WHEN p.AttendanceStatus = 'Absent' THEN 'Absent'
                    WHEN p.AttendanceStatus = 'Excused' THEN 'Excused'
                    WHEN p.AttendanceStatus = 'Late' THEN 'Late'
                    ELSE p.AttendanceStatus
                END AS AttendanceStatusDisplay,
                p.AssignedAt, p.AssignedBy, '' AS AssignedByName,
                p.PreviousSessionId, p.ReassignmentReason, 
                p.ReassignedAt, p.ReassignedBy, '' AS ReassignedByName,
                p.NotificationSent, p.NotificationSentAt
            FROM tpl_ClassroomSessionParticipants p
            INNER JOIN tpl_ClassroomSessions s ON p.SessionId = s.Id
            WHERE s.ClassroomId = @ClassroomId 
                AND p.SessionId = @SessionId 
                AND p.TenantId = @TenantId 
                AND p.IsDeleted = 0
            ORDER BY p.FullName ASC";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        return (await connection.QueryAsync<ClassroomParticipantDto>(sql, new
        {
            ClassroomId = classroomId,
            SessionId = sessionId,
            TenantId = _tenantContext.TenantId
        })).ToList();
    }

    public async Task<bool> IsTrainingUsedInClassroom(Guid trainingId, CancellationToken cancellationToken = default)
    {
        return await _context.Classrooms
            .AnyAsync(c => c.TrainingId == trainingId && !c.IsDeleted, cancellationToken);
    }

    #endregion
}
