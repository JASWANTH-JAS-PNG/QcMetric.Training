using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Domain.Enums;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Infrastructure.Helpers;
using QcMetric.Training.Infrastructure.Services;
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
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly IUserNameEnricher _userNameEnricher;
    private readonly ILogger<ClassroomRepository> _logger;

    public ClassroomRepository(
        ApplicationDbContext context,
        ITenantConnectionResolver connectionResolver,
        ITenantContextAccessor tenantAccessor,
        IUserNameEnricher userNameEnricher,
        ILogger<ClassroomRepository> logger)
    {
        _context = context;
        _connectionResolver = connectionResolver;
        _tenantAccessor = tenantAccessor;
        _userNameEnricher = userNameEnricher;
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
        classroom.DeletedBy = _tenantAccessor.TenantContext?.UserId ?? "System";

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
        var whereClause = SqlFilterBuilder.BuildWhereClause(
            tableAlias: "c",
            includeSoftDeleteFilter: true,
            includeTenantFilter: true,
            includePlantLocationFilter: true,
            tenantId: GetTenantIdGuid(),
            PlantLocationId: GetPlantLocationIdGuid());

        var sql = $@"
            SELECT 
                c.Id, c.ClassroomCode, c.TrainingId, c.TrainingTitle, c.TrainingCode, c.Description,
                c.Category, c.Department, c.DeliveryMode, c.Status, 
                c.StatusChangedAt, c.StatusChangedBy,
                c.TrainerIds, c.TrainerNames,
                c.TotalCapacity, c.TotalAttendees,
                c.StartDate, c.EndDate, c.Notes,
                c.CreatedAt, c.CreatedBy, c.UpdatedAt, c.UpdatedBy,
                t.CategoryId, t.CategoryName, t.SubCategories, t.TrainingType,
                t.Version, t.DurationValue, t.DurationUnit
            FROM tr_Classrooms c
            LEFT JOIN tr_TrainingCatalogues t ON c.TrainingId = t.Id AND t.IsDeleted = 0
            WHERE c.Id = @Id AND {whereClause}";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        var classroom = await connection.QueryFirstOrDefaultAsync<ClassroomDto>(sql, new
        {
            Id = id,
            TenantId = _tenantAccessor.TenantContext?.TenantId,
            PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId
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

            // Set display values - resolve enum name
            classroom.StatusDisplay = Enum.TryParse<ClassroomStatus>(classroom.Status, out var statusEnum)
                ? statusEnum.ToString()
                : classroom.Status;

            // Enrich classroom-level user names
            await _userNameEnricher.EnrichAsync(classroom, cfg => cfg
                .User("CreatedBy", "CreatedByName")
                .User("UpdatedBy", "UpdatedByName")
                .User("StatusChangedBy", "StatusChangedByName"));

            // Enrich trainer user names
            if (classroom.Trainers.Any())
            {
                await _userNameEnricher.EnrichAsync(classroom.Trainers, cfg => cfg
                    .User("AssignedBy", "AssignedByName")
                    .User("RemovedBy", "RemovedByName")
                    .User("CreatedBy", "CreatedByName")
                    .User("UpdatedBy", "UpdatedByName"));
            }

            // Enrich session-level user names
            if (classroom.Sessions.Any())
            {
                await _userNameEnricher.EnrichAsync(classroom.Sessions, cfg => cfg
                    .User("TrainerChangedBy", "TrainerChangedByName")
                    .User("AttendanceFinalizedBy", "AttendanceFinalizedByName")
                    .User("CreatedBy", "CreatedByName")
                    .User("UpdatedBy", "UpdatedByName"));
            }

            // Enrich session child collections
            foreach (var session in classroom.Sessions)
            {
                if (session.Participants.Any())
                {
                    await _userNameEnricher.EnrichAsync(session.Participants, cfg => cfg
                        .User("AssignedBy", "AssignedByName")
                        .User("ReassignedBy", "ReassignedByName")
                        .User("CreatedBy", "CreatedByName")
                        .User("UpdatedBy", "UpdatedByName"));
                }

                if (session.Attendance.Any())
                {
                    await _userNameEnricher.EnrichAsync(session.Attendance, cfg => cfg
                        .User("AttendanceMarkedBy", "AttendanceMarkedByName")
                        .User("LastModifiedBy", "LastModifiedByName"));
                }
            }
        }

        return classroom;
    }

    public async Task<List<ClassroomListDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var whereClause = SqlFilterBuilder.BuildWhereClause(
            tableAlias: "c",
            includeSoftDeleteFilter: true,
            includeTenantFilter: true,
            includePlantLocationFilter: true,
            tenantId: GetTenantIdGuid(),
            PlantLocationId: GetPlantLocationIdGuid());

        var sql = $@"
            SELECT 
                c.Id, c.ClassroomCode, c.TrainingTitle, c.TrainingCode, c.Description,
                c.Status, c.StartDate, c.EndDate, c.Category, c.Department,
                c.TotalAttendees, c.TotalCapacity,
                (SELECT COUNT(*) FROM tr_ClassroomSessions WHERE ClassroomId = c.Id AND IsDeleted = 0) as SessionCount,
                STUFF((SELECT ', ' + TrainerName 
                       FROM tr_ClassroomTrainers 
                       WHERE ClassroomId = c.Id AND IsActive = 1 AND IsDeleted = 0
                       FOR XML PATH('')), 1, 2, '') as TrainerNames
            FROM tr_Classrooms c
            WHERE {whereClause}
            ORDER BY c.CreatedAt DESC";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        var classrooms = (await connection.QueryAsync<ClassroomListDto>(sql, new
        {
            TenantId = _tenantAccessor.TenantContext?.TenantId,
            PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId
        })).ToList();

        foreach (var classroom in classrooms)
        {
            classroom.StatusDisplay = Enum.TryParse<ClassroomStatus>(classroom.Status, out var statusEnum)
                ? statusEnum.ToString()
                : classroom.Status;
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
        var whereClause = SqlFilterBuilder.BuildWhereClause(
            tableAlias: "c",
            includeSoftDeleteFilter: true,
            includeTenantFilter: true,
            includePlantLocationFilter: true,
            tenantId: GetTenantIdGuid(),
            PlantLocationId: GetPlantLocationIdGuid());

        var sql = $@"
            SELECT 
                c.Id, c.ClassroomCode, c.TrainingTitle, c.TrainingCode, c.Description,
                c.Status, c.StartDate, c.EndDate, c.Category, c.Department,
                c.TotalAttendees, c.TotalCapacity,
                (SELECT COUNT(*) FROM tr_ClassroomSessions WHERE ClassroomId = c.Id AND IsDeleted = 0) as SessionCount,
                STUFF((SELECT ', ' + TrainerName 
                       FROM tr_ClassroomTrainers 
                       WHERE ClassroomId = c.Id AND IsActive = 1 AND IsDeleted = 0
                       FOR XML PATH('')), 1, 2, '') as TrainerNames
            FROM tr_Classrooms c
            WHERE {whereClause}
                AND (@SearchTerm IS NULL OR c.TrainingTitle LIKE '%' + @SearchTerm + '%' 
                     OR c.TrainingCode LIKE '%' + @SearchTerm + '%')
                AND (@Status IS NULL OR c.Status = @Status)
                AND (@Category IS NULL OR c.Category = @Category)
                AND (@Department IS NULL OR c.Department = @Department)
            ORDER BY c.CreatedAt DESC";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        var classrooms = (await connection.QueryAsync<ClassroomListDto>(sql, new
        {
            TenantId = _tenantAccessor.TenantContext?.TenantId,
            PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId,
            SearchTerm = searchTerm,
            Status = status,
            Category = category,
            Department = department
        })).ToList();

        foreach (var classroom in classrooms)
        {
            classroom.StatusDisplay = Enum.TryParse<ClassroomStatus>(classroom.Status, out var statusEnum)
                ? statusEnum.ToString()
                : classroom.Status;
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
        string? sortBy,
        string? sortDirection,
        CancellationToken cancellationToken = default)
    {
        // Whitelist of sortable columns to prevent SQL injection
        var allowedSortColumns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "TrainingTitle", "c.TrainingTitle" },
            { "TrainingCode",  "c.TrainingCode" },
            { "Status",        "c.Status" },
            { "StartDate",     "c.StartDate" },
            { "EndDate",       "c.EndDate" },
            { "Category",      "c.Category" },
            { "Department",    "c.Department" },
            { "CreatedAt",     "c.CreatedAt" }
        };

        var orderColumn = (!string.IsNullOrWhiteSpace(sortBy) && allowedSortColumns.TryGetValue(sortBy, out var col))
            ? col
            : "c.CreatedAt";

        var orderDir = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";

        var whereClause = SqlFilterBuilder.BuildWhereClause(
            tableAlias: "c",
            includeSoftDeleteFilter: true,
            includeTenantFilter: true,
            includePlantLocationFilter: true,
            tenantId: GetTenantIdGuid(),
            PlantLocationId: GetPlantLocationIdGuid());

        var sql = $@"
            SELECT 
                c.Id, c.ClassroomCode, c.TrainingTitle, c.TrainingCode, c.Description,
                c.Status, c.StartDate, c.EndDate, c.Category, c.Department,
                c.TotalAttendees, c.TotalCapacity,
                (SELECT COUNT(*) FROM tr_ClassroomSessions WHERE ClassroomId = c.Id AND IsDeleted = 0) as SessionCount,
                STUFF((SELECT ', ' + TrainerName 
                       FROM tr_ClassroomTrainers 
                       WHERE ClassroomId = c.Id AND IsActive = 1 AND IsDeleted = 0
                       FOR XML PATH('')), 1, 2, '') as TrainerNames
            FROM tr_Classrooms c
            WHERE {whereClause}
                AND (@SearchTerm IS NULL OR c.TrainingTitle LIKE '%' + @SearchTerm + '%' 
                     OR c.TrainingCode LIKE '%' + @SearchTerm + '%')
                AND (@Status IS NULL OR c.Status = @Status)
                AND (@Category IS NULL OR c.Category = @Category)
                AND (@Department IS NULL OR c.Department = @Department)
            ORDER BY {orderColumn} {orderDir}
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

            SELECT COUNT(*)
            FROM tr_Classrooms c
            WHERE {whereClause}
                AND (@SearchTerm IS NULL OR c.TrainingTitle LIKE '%' + @SearchTerm + '%' 
                     OR c.TrainingCode LIKE '%' + @SearchTerm + '%')
                AND (@Status IS NULL OR c.Status = @Status)
                AND (@Category IS NULL OR c.Category = @Category)
                AND (@Department IS NULL OR c.Department = @Department);";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        using var multi = await connection.QueryMultipleAsync(sql, new
        {
            TenantId = _tenantAccessor.TenantContext?.TenantId,
            PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId,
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
            classroom.StatusDisplay = Enum.TryParse<ClassroomStatus>(classroom.Status, out var statusEnum)
                ? statusEnum.ToString()
                : classroom.Status;
            if (classroom.TotalCapacity > 0)
            {
                classroom.CapacityUtilization = (decimal)classroom.TotalAttendees / classroom.TotalCapacity * 100;
            }
        }

        return (classrooms, totalCount);
    }

    public async Task<ClassroomSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var whereClause = SqlFilterBuilder.BuildWhereClause(
            tableAlias: "c",
            includeSoftDeleteFilter: true,
            includeTenantFilter: true,
            includePlantLocationFilter: true,
            tenantId: GetTenantIdGuid(),
            PlantLocationId: GetPlantLocationIdGuid());

        var sql = $@"
            SELECT 
                COUNT(*) as TotalClassrooms,
                SUM(CASE WHEN c.Status = 'Scheduled' THEN 1 ELSE 0 END) as ScheduledClassrooms,
                SUM(CASE WHEN c.Status = 'Completed' THEN 1 ELSE 0 END) as CompletedClassrooms,
                SUM(CASE WHEN c.Status = 'InProgress' THEN 1 ELSE 0 END) as InProgressClassrooms,
                SUM(CASE WHEN c.Status = 'Draft' THEN 1 ELSE 0 END) as DraftClassrooms,
                SUM(CASE WHEN c.Status = 'Cancelled' THEN 1 ELSE 0 END) as CancelledClassrooms
            FROM tr_Classrooms c
            WHERE {whereClause}";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        return await connection.QueryFirstAsync<ClassroomSummaryDto>(sql, new
        {
            TenantId = _tenantAccessor.TenantContext?.TenantId,
            PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId
        });
    }

    public async Task<List<ClassroomSessionDto>> GetSessionsByClassroomIdAsync(Guid classroomId, CancellationToken cancellationToken = default)
    {
        var sessionWhereClause = SqlFilterBuilder.BuildWhereClause(
            tableAlias: "s",
            includeSoftDeleteFilter: true,
            includeTenantFilter: true,
            includePlantLocationFilter: true,
            tenantId: GetTenantIdGuid(),
            PlantLocationId: GetPlantLocationIdGuid());

        var participantWhereClause = SqlFilterBuilder.BuildWhereClause(
            tableAlias: "p",
            includeSoftDeleteFilter: true,
            includeTenantFilter: true,
            includePlantLocationFilter: true,
            tenantId: GetTenantIdGuid(),
            PlantLocationId: GetPlantLocationIdGuid());

        var attendanceWhereClause = SqlFilterBuilder.BuildWhereClause(
            tableAlias: "a",
            includeSoftDeleteFilter: true,
            includeTenantFilter: true,
            includePlantLocationFilter: true,
            tenantId: GetTenantIdGuid(),
            PlantLocationId: GetPlantLocationIdGuid());

        var sql = $@"
            SELECT 
                s.Id, s.ClassroomId, s.SessionName, s.SessionNumber,
                s.PlatformType, s.MeetingPlatformId, s.MeetingPlatformName,
                s.VirtualLink, s.RoomId, s.RoomName, s.RoomCapacity, s.Location,
                s.StartDateTime, s.Duration, s.DurationUnit, s.EndDateTime,
                s.AssignedTrainerId, s.AssignedTrainerName,
                s.PreviousTrainerId, s.PreviousTrainerName,
                s.TrainerChangedAt, s.TrainerChangedBy, s.TrainerChangeReason,
                s.MaxParticipants, s.CurrentParticipants,
                s.AttendanceFinalized, s.AttendanceFinalizedAt, s.AttendanceFinalizedBy,
                s.CreatedAt, s.CreatedBy, s.UpdatedAt, s.UpdatedBy
            FROM tr_ClassroomSessions s
            WHERE s.ClassroomId = @ClassroomId AND {sessionWhereClause}
            ORDER BY s.SessionNumber";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        var sessions = (await connection.QueryAsync<ClassroomSessionDto>(sql, new
        {
            ClassroomId = classroomId,
            TenantId = _tenantAccessor.TenantContext?.TenantId,
            PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId
        })).ToList();

        foreach (var session in sessions)
        {
            session.PlatformTypeDisplay = session.PlatformType;
            session.DurationDisplay = $"{session.Duration} {session.DurationUnit}";

            // Load participants
            var participantSql = $@"
                SELECT 
                    p.Id, p.SessionId, p.UserId, p.EmployeeId, p.FullName, p.Department,
                    p.Email, p.PhoneNumber, p.JobTitle, p.AttendanceStatus, p.AssignedAt, p.AssignedBy,
                    p.PreviousSessionId, p.ReassignmentReason, p.ReassignedAt, p.ReassignedBy,
                    p.NotificationSent, p.NotificationSentAt,
                    p.CreatedAt, p.CreatedBy, p.UpdatedAt, p.UpdatedBy
                FROM tr_ClassroomSessionParticipants p
                WHERE p.SessionId = @SessionId AND {participantWhereClause}
                ORDER BY p.FullName";

            session.Participants = (await connection.QueryAsync<ClassroomParticipantDto>(participantSql, new
            {
                SessionId = session.Id,
                TenantId = _tenantAccessor.TenantContext?.TenantId,
                PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId
            })).ToList();

            foreach (var participant in session.Participants)
            {
                participant.AttendanceStatusDisplay = participant.AttendanceStatus;
            }

            // Load attendance records for this session
            var attendanceSql = $@"
                SELECT 
                    a.Id, a.SessionId, a.ParticipantId, a.UserId, a.EmployeeId,
                    a.FullName, a.Department, a.AttendanceStatus, a.Notes,
                    a.AttendanceMarkedAt, a.AttendanceMarkedBy,
                    a.LastModifiedAt, a.LastModifiedBy,
                    CASE 
                        WHEN a.AttendanceStatus = 'NotMarked' THEN 'Not Marked'
                        WHEN a.AttendanceStatus = 'Present'   THEN 'Present'
                        WHEN a.AttendanceStatus = 'Absent'    THEN 'Absent'
                        WHEN a.AttendanceStatus = 'Excused'   THEN 'Excused'
                        WHEN a.AttendanceStatus = 'Late'      THEN 'Late'
                        ELSE a.AttendanceStatus
                    END AS AttendanceStatusDisplay
                FROM tr_ClassroomAttendances a
                WHERE a.SessionId = @SessionId AND {attendanceWhereClause}
                ORDER BY a.FullName";

            session.Attendance = (await connection.QueryAsync<ClassroomAttendanceDto>(attendanceSql, new
            {
                SessionId = session.Id,
                TenantId = _tenantAccessor.TenantContext?.TenantId,
                PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId
            })).ToList();
        }

        return sessions;
    }

    public async Task<List<ClassroomTrainerDto>> GetTrainersByClassroomIdAsync(Guid classroomId, CancellationToken cancellationToken = default)
    {
        var whereClause = SqlFilterBuilder.BuildWhereClause(
            tableAlias: "t",
            includeSoftDeleteFilter: true,
            includeTenantFilter: true,
            includePlantLocationFilter: true,
            tenantId: GetTenantIdGuid(),
            PlantLocationId: GetPlantLocationIdGuid());

        var sql = $@"
            SELECT 
                t.Id, t.ClassroomId, t.TrainerId, t.TrainerName, t.TrainerEmail,
                t.Department, t.PhoneNumber,
                t.IsActive, t.AssignedAt, t.AssignedBy, t.RemovedAt, t.RemovedBy,
                t.RemovalReason, t.SessionsConducted,
                t.CreatedAt, t.CreatedBy, t.UpdatedAt, t.UpdatedBy
            FROM tr_ClassroomTrainers t
            WHERE t.ClassroomId = @ClassroomId AND {whereClause}
            ORDER BY t.IsActive DESC, t.AssignedAt DESC";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        return (await connection.QueryAsync<ClassroomTrainerDto>(sql, new
        {
            ClassroomId = classroomId,
            TenantId = _tenantAccessor.TenantContext?.TenantId,
            PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId
        })).ToList();
    }

    public async Task<List<ClassroomParticipantDto>> GetSessionParticipantsAsync(Guid classroomId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        var whereClause = SqlFilterBuilder.BuildWhereClause(
            tableAlias: "p",
            includeSoftDeleteFilter: true,
            includeTenantFilter: true,
            includePlantLocationFilter: true,
            tenantId: GetTenantIdGuid(),
            PlantLocationId: GetPlantLocationIdGuid());

        var sql = $@"
            SELECT 
                p.Id, p.SessionId, p.UserId, p.EmployeeId, p.FullName, 
                p.Department, p.Email, p.PhoneNumber, p.JobTitle, p.AttendanceStatus,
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
            FROM tr_ClassroomSessionParticipants p
            INNER JOIN tr_ClassroomSessions s ON p.SessionId = s.Id
            WHERE s.ClassroomId = @ClassroomId 
                AND p.SessionId = @SessionId 
                AND {whereClause}
            ORDER BY p.FullName ASC";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        return (await connection.QueryAsync<ClassroomParticipantDto>(sql, new
        {
            ClassroomId = classroomId,
            SessionId = sessionId,
            TenantId = _tenantAccessor.TenantContext?.TenantId,
            PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId
        })).ToList();
    }

    public async Task<bool> IsTrainingUsedInClassroom(Guid trainingId, CancellationToken cancellationToken = default)
    {
        return await _context.Classrooms
            .AnyAsync(c => c.TrainingId == trainingId && !c.IsDeleted, cancellationToken);
    }

    #endregion

    #region Private Helpers

    /// <summary>
    /// Gets tenant ID as Guid for SqlFilterBuilder validation
    /// </summary>
    private Guid GetTenantIdGuid()
    {
        return Guid.TryParse(_tenantAccessor.TenantContext?.TenantId, out var tid) ? tid : Guid.Empty;
    }

    /// <summary>
    /// Gets plant location ID as Guid for SqlFilterBuilder
    /// </summary>
    private Guid? GetPlantLocationIdGuid()
    {
        return Guid.TryParse(_tenantAccessor.TenantContext?.PlantLocationId, out var plid) ? plid : null;
    }

    #endregion
}
