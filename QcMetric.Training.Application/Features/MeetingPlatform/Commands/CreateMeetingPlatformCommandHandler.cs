using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.MeetingPlatform.Commands;

public class CreateMeetingPlatformCommandHandler : ICommandHandler<CreateMeetingPlatformCommand, ValueDataResponse<MeetingPlatformDto>>
{
    private readonly IMeetingPlatformRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public CreateMeetingPlatformCommandHandler(
        IMeetingPlatformRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<MeetingPlatformDto>> HandleAsync(CreateMeetingPlatformCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        var plantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<MeetingPlatformDto>.Failure("Invalid tenant information");
        }

        // Check if platform code already exists
        var existingPlatform = await _repository.GetByPlatformCodeAsync(request.Request.PlatformCode, Guid.Parse(tenantId));
        if (existingPlatform != null)
        {
            return ValueDataResponse<MeetingPlatformDto>.Failure("Platform code already exists");
        }

        var entity = new Domain.Entities.MeetingPlatform
        {
            Id = Guid.NewGuid(),
            PlatformCode = request.Request.PlatformCode,
            Name = request.Request.Name,
            PlatformType = request.Request.PlatformType,
            Description = request.Request.Description,
            MeetingLink = request.Request.MeetingLink,
            Status = request.Request.Status,
            ExternalCategoryId = request.Request.ExternalCategoryId,
            IsActive = request.Request.IsActive,
            DisplayOrder = request.Request.DisplayOrder,
            TenantId = tenantId,
            PlantLocationId = plantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            IsDeleted = false
        };

        var created = await _repository.AddAsync(entity);

        var dto = new MeetingPlatformDto
        {
            Id = created.Id,
            PlatformCode = created.PlatformCode,
            Name = created.Name,
            PlatformType = created.PlatformType,
            Description = created.Description,
            MeetingLink = created.MeetingLink,
            Status = created.Status,
            ExternalCategoryId = created.ExternalCategoryId,
            IsActive = created.IsActive,
            DisplayOrder = created.DisplayOrder,
            TenantId = Guid.TryParse(created.TenantId, out var tid) ? tid : Guid.Empty,
            PlantLocationId = Guid.TryParse(created.PlantLocationId, out var plid) ? plid : null,
            CreatedAt = created.CreatedAt,
            CreatedBy = created.CreatedBy,
            UpdatedAt = created.UpdatedAt,
            UpdatedBy = created.UpdatedBy,
            Rooms = new List<RoomDto>()
        };

        return ValueDataResponse<MeetingPlatformDto>.Success(dto, "Meeting platform created successfully");
    }
}
