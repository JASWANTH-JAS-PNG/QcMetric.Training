using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;
using System.Text.Json;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Commands;

public class CreateTrainingAssignmentCommandHandler
    : ICommandHandler<CreateTrainingAssignmentCommand, ValueDataResponse<List<TrainingAssignmentDto>>>
{
    private readonly ITrainingAssignmentRepository _assignmentRepo;
    private readonly ITrainingCatalogueRepository _catalogueRepo;
    private readonly ICurriculumRepository _curriculumRepo;
    private readonly ITrainingGroupRepository _groupRepo;
    private readonly ITenantContextAccessor _tenantAccessor;

    private static readonly string[] ValidAssignmentLevels =
        { "Individual", "Group", "Department", "Role", "Plant", "Organization" };

    private static readonly string[] ValidPriorities = { "Low", "Normal", "High", "Critical" };

    public CreateTrainingAssignmentCommandHandler(
        ITrainingAssignmentRepository assignmentRepo,
        ITrainingCatalogueRepository catalogueRepo,
        ICurriculumRepository curriculumRepo,
        ITrainingGroupRepository groupRepo,
        ITenantContextAccessor tenantAccessor)
    {
        _assignmentRepo = assignmentRepo;
        _catalogueRepo = catalogueRepo;
        _curriculumRepo = curriculumRepo;
        _groupRepo = groupRepo;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<List<TrainingAssignmentDto>>> HandleAsync(
        CreateTrainingAssignmentCommand command, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        var plantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return ValueDataResponse<List<TrainingAssignmentDto>>.Failure("Invalid tenant information");

        var req = command.Request;
        var tenantGuid = Guid.Parse(tenantId);

        // ---------- Validate AssignmentLevel ----------
        if (!ValidAssignmentLevels.Contains(req.AssignmentLevel))
            return ValueDataResponse<List<TrainingAssignmentDto>>.Failure(
                $"Invalid AssignmentLevel '{req.AssignmentLevel}'. Must be one of: {string.Join(", ", ValidAssignmentLevels)}");

        // ---------- Validate TrainingType ----------
        if (req.TrainingType != "Training" && req.TrainingType != "Curriculum" && req.TrainingType != "Exam")
            return ValueDataResponse<List<TrainingAssignmentDto>>.Failure(
                "TrainingType must be 'Training', 'Curriculum', or 'Exam'");

        // ---------- Validate TypeId ----------
        if (req.TypeId == Guid.Empty)
            return ValueDataResponse<List<TrainingAssignmentDto>>.Failure(
                "TypeId is required. Provide the ID of the Training Course, Curriculum, or Exam.");

        // Validate the referenced entity exists
        if (req.TrainingType == "Training" || req.TrainingType == "Course")
        {
            var catalogue = await _catalogueRepo.GetByIdAsync(req.TypeId, tenantGuid);
            if (catalogue == null)
                return ValueDataResponse<List<TrainingAssignmentDto>>.Failure($"Training course '{req.TypeId}' not found");
        }
        else if (req.TrainingType == "Curriculum")
        {
            var curriculum = await _curriculumRepo.GetByIdAsync(req.TypeId);
            if (curriculum == null)
                return ValueDataResponse<List<TrainingAssignmentDto>>.Failure($"Curriculum '{req.TypeId}' not found");
        }
        // For "Exam" type, we trust the TypeId since exam is managed by a separate service

        // ---------- Validate target entity FK ----------
        var validationError = ValidateAssignmentTarget(req);
        if (validationError != null)
            return ValueDataResponse<List<TrainingAssignmentDto>>.Failure(validationError);

        // ---------- Validate priority ----------
        if (!ValidPriorities.Contains(req.Priority))
            req.Priority = "Normal";

        // ---------- Check for duplicate active assignment ----------
        if (req.TypeId != Guid.Empty)
        {
            var isDuplicate = await _assignmentRepo.HasActiveAssignmentAsync(
                req.TypeId, req.TrainingType, req.AssignmentLevel, tenantGuid,
                assignedToUserId: req.AssignedToUserId,
                assignedToGroupId: req.AssignedToGroupId);

            if (isDuplicate)
            {
                var targetDesc = req.AssignmentLevel == "Individual" ? $"user '{req.AssignedToUserId}'" :
                                 req.AssignmentLevel == "Group" ? $"group '{req.AssignedToGroupId}'" :
                                 req.AssignmentLevel;
                return ValueDataResponse<List<TrainingAssignmentDto>>.Failure(
                    $"An active assignment for this {req.TrainingType} already exists for {targetDesc}. Duplicate assignment skipped.");
            }
        }

        // ---------- Create the assignment ----------
        var assignmentId = Guid.NewGuid();
        var assignment = new Domain.Entities.TrainingAssignment
        {
            Id = assignmentId,
            AssignmentLevel = req.AssignmentLevel,
            TrainingType = req.TrainingType,
            TypeId = req.TypeId,
            AssignedToUserId = req.AssignedToUserId,
            AssignedToGroupId = req.AssignedToGroupId,
            AssignedToDepartmentId = req.AssignedToDepartmentId,
            AssignedToRoleId = req.AssignedToRoleId,
            AssignedToPlantId = req.AssignedToPlantId,
            AssignedToOrganizationId = req.AssignedToOrganizationId,
            ValidityDays = req.ValidityDays,
            ValidityFromDate = req.ValidityFromDate,
            DueDate = req.DueDate,
            Priority = req.Priority,
            VersionNumber = 1,
            IsActive = true,
            AssignedByUserId = userId,
            AssignedDate = DateTime.UtcNow,
            Remarks = req.Remarks,
            TenantId = tenantId,
            PlantLocationId = plantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        await _assignmentRepo.AddAsync(assignment);

        // ---------- Create initial version snapshot ----------
        var version = new TrainingAssignmentVersion
        {
            Id = Guid.NewGuid(),
            AssignmentId = assignmentId,
            VersionNumber = 1,
            ChangeType = "Created",
            SnapshotData = JsonSerializer.Serialize(assignment),
            ChangedByUserId = userId,
            ChangedAt = DateTime.UtcNow,
            TenantId = tenantId,
            PlantLocationId = plantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };
        await _assignmentRepo.AddVersionAsync(version);

        // ---------- Auto-resolve to user training records ----------
        await ResolveUserTrainingRecordsAsync(assignment, tenantId, plantLocationId, userId, tenantGuid);

        // Map to DTO
        var dto = MapToDto(assignment);

        return ValueDataResponse<List<TrainingAssignmentDto>>.Success(
            new List<TrainingAssignmentDto> { dto },
            "Assignment created successfully");
    }

    /// <summary>
    /// Resolves the assignment to individual UserTrainingRecord entries.
    /// For Individual: creates one record.
    /// For Group: resolves group members and creates records for each.
    /// For Curriculum: creates one record per course in the curriculum.
    /// </summary>
    private async Task ResolveUserTrainingRecordsAsync(
        Domain.Entities.TrainingAssignment assignment,
        string tenantId, string plantLocationId, string userId, Guid tenantGuid)
    {
        // Resolve target users based on AssignmentLevel
        var targetUsers = await ResolveTargetUsersAsync(assignment, tenantGuid);
        if (targetUsers.Count == 0) return;

        // Resolve courses based on TrainingType
        var courseIds = new List<Guid>();
        Guid? sourceCurriculumId = null;

        if ((assignment.TrainingType == "Course" || assignment.TrainingType == "Training") && assignment.TypeId.HasValue)
        {
            courseIds.Add(assignment.TypeId.Value);
        }
        else if (assignment.TrainingType == "Curriculum" && assignment.TypeId.HasValue)
        {
            sourceCurriculumId = assignment.TypeId;
            var curriculum = await _curriculumRepo.GetByIdAsync(assignment.TypeId.Value);
            if (curriculum?.CurriculumTrainings != null)
            {
                courseIds.AddRange(curriculum.CurriculumTrainings
                    .Where(ct => ct.TrainingId != Guid.Empty)
                    .Select(ct => ct.TrainingId));
            }
        }
        else if (assignment.TrainingType == "Exam" && assignment.TypeId.HasValue)
        {
            // For Exam type, we still create a user training record referencing the exam
            courseIds.Add(assignment.TypeId.Value);
        }

        var records = new List<UserTrainingRecord>();
        var maps = new List<UserTrainingRecordAssignmentMap>();

        foreach (var (targetUserId, targetUserName, targetEmail, targetDept, targetRole) in targetUsers)
        {
            foreach (var courseId in courseIds)
            {
                // Check for existing active record (deduplication)
                var existingRecord = await _assignmentRepo.GetActiveUserTrainingRecordAsync(
                    targetUserId, courseId, tenantGuid);

                Guid recordId;
                if (existingRecord != null)
                {
                    // Reuse existing record, just add a map entry
                    recordId = existingRecord.Id;
                }
                else
                {
                    // Create new UserTrainingRecord
                    recordId = Guid.NewGuid();
                    var record = new UserTrainingRecord
                    {
                        Id = recordId,
                        UserId = targetUserId,
                        TrainingCourseId = courseId,
                        UserName = targetUserName,
                        Email = targetEmail,
                        Department = targetDept,
                        Role = targetRole,
                        Status = "Assigned",
                        AssignedDate = DateTime.UtcNow,
                        DueDate = assignment.DueDate,
                        ValidFrom = assignment.ValidityFromDate ?? DateTime.UtcNow,
                        ValidUntil = assignment.ValidityDays.HasValue
                            ? (assignment.ValidityFromDate ?? DateTime.UtcNow).AddDays(assignment.ValidityDays.Value)
                            : null,
                        AttemptNumber = 1,
                        IsLatestAttempt = true,
                        IsActive = true,
                        TenantId = tenantId,
                        PlantLocationId = plantLocationId,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = userId
                    };
                    records.Add(record);
                }

                // Create map entry
                maps.Add(new UserTrainingRecordAssignmentMap
                {
                    Id = Guid.NewGuid(),
                    RecordId = recordId,
                    AssignmentId = assignment.Id,
                    SourceCurriculumId = sourceCurriculumId,
                    TenantId = tenantId,
                    PlantLocationId = plantLocationId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                });
            }

            // Create curriculum progress if applicable
            if (assignment.TrainingType == "Curriculum" && assignment.TypeId.HasValue)
            {
                var progress = new UserCurriculumProgress
                {
                    Id = Guid.NewGuid(),
                    UserId = targetUserId,
                    AssignmentId = assignment.Id,
                    CurriculumId = assignment.TypeId.Value,
                    TotalCourses = courseIds.Count,
                    CompletedCourses = 0,
                    InProgressCourses = 0,
                    OverallPercentage = 0,
                    Status = "Assigned",
                    DueDate = assignment.DueDate,
                    ValidFrom = assignment.ValidityFromDate ?? DateTime.UtcNow,
                    ValidUntil = assignment.ValidityDays.HasValue
                        ? (assignment.ValidityFromDate ?? DateTime.UtcNow).AddDays(assignment.ValidityDays.Value)
                        : null,
                    TenantId = tenantId,
                    PlantLocationId = plantLocationId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };
                await _assignmentRepo.AddCurriculumProgressAsync(progress);
            }
        }

        if (records.Count > 0)
            await _assignmentRepo.AddUserTrainingRecordsRangeAsync(records);

        if (maps.Count > 0)
            await _assignmentRepo.AddAssignmentMapsRangeAsync(maps);
    }

    /// <summary>
    /// Resolves target users based on assignment level
    /// </summary>
    private async Task<List<(string UserId, string? UserName, string? Email, string? Department, string? Role)>>
        ResolveTargetUsersAsync(Domain.Entities.TrainingAssignment assignment, Guid tenantGuid)
    {
        var users = new List<(string UserId, string? UserName, string? Email, string? Department, string? Role)>();

        switch (assignment.AssignmentLevel)
        {
            case "Individual":
                if (!string.IsNullOrEmpty(assignment.AssignedToUserId))
                {
                    users.Add((assignment.AssignedToUserId, null, null, null, null));
                }
                break;

            case "Group":
                if (assignment.AssignedToGroupId.HasValue)
                {
                    var groupUsers = await _catalogueRepo.GetEntityUsersAsync(
                        assignment.AssignedToGroupId.Value, "TrainingGroup", "Member");
                    foreach (var gu in groupUsers)
                    {
                        users.Add((gu.UserId, gu.UserName, gu.Email, gu.DepartmentName, gu.RoleName));
                    }
                }
                break;

            // Department, Role, Plant, Organization:
            // These would typically resolve via a user lookup service.
            // For now, the assignment is recorded and user resolution happens
            // when users matching the criteria join or via a background job.
            case "Department":
            case "Role":
            case "Plant":
            case "Organization":
                // These levels create the assignment record but don't auto-resolve
                // to individual records immediately. A background service or trigger
                // handles the resolution when new users match the criteria.
                break;
        }

        return users;
    }

    private static string? ValidateAssignmentTarget(Shared.DTOs.Requests.CreateTrainingAssignmentRequest req)
    {
        return req.AssignmentLevel switch
        {
            "Individual" when string.IsNullOrEmpty(req.AssignedToUserId) =>
                "AssignedToUserId is required when AssignmentLevel is 'Individual'",
            "Group" when !req.AssignedToGroupId.HasValue =>
                "AssignedToGroupId is required when AssignmentLevel is 'Group'",
            "Department" when string.IsNullOrEmpty(req.AssignedToDepartmentId) =>
                "AssignedToDepartmentId is required when AssignmentLevel is 'Department'",
            "Role" when string.IsNullOrEmpty(req.AssignedToRoleId) =>
                "AssignedToRoleId is required when AssignmentLevel is 'Role'",
            "Plant" when string.IsNullOrEmpty(req.AssignedToPlantId) =>
                "AssignedToPlantId is required when AssignmentLevel is 'Plant'",
            "Organization" when string.IsNullOrEmpty(req.AssignedToOrganizationId) =>
                "AssignedToOrganizationId is required when AssignmentLevel is 'Organization'",
            _ => null
        };
    }

    private static TrainingAssignmentDto MapToDto(Domain.Entities.TrainingAssignment e)
    {
        return new TrainingAssignmentDto
        {
            Id = e.Id,
            AssignmentLevel = e.AssignmentLevel,
            TrainingType = e.TrainingType,
            TypeId = e.TypeId,
            AssignedToUserId = e.AssignedToUserId,
            AssignedToGroupId = e.AssignedToGroupId,
            AssignedToDepartmentId = e.AssignedToDepartmentId,
            AssignedToRoleId = e.AssignedToRoleId,
            AssignedToPlantId = e.AssignedToPlantId,
            AssignedToOrganizationId = e.AssignedToOrganizationId,
            ValidityDays = e.ValidityDays,
            ValidityFromDate = e.ValidityFromDate,
            DueDate = e.DueDate,
            Priority = e.Priority,
            VersionNumber = e.VersionNumber,
            IsActive = e.IsActive,
            AssignedByUserId = e.AssignedByUserId,
            AssignedDate = e.AssignedDate,
            Remarks = e.Remarks,
            TenantId = e.TenantId,
            CreatedAt = e.CreatedAt,
            CreatedBy = e.CreatedBy,
            UpdatedAt = e.UpdatedAt,
            UpdatedBy = e.UpdatedBy
        };
    }
}
