using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.MeetingPlatform.Commands;

public class UpdateMeetingPlatformCommandHandler : ICommandHandler<UpdateMeetingPlatformCommand, ValueDataResponse<MeetingPlatformDto>>
{
    private readonly IMeetingPlatformRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public UpdateMeetingPlatformCommandHandler(
        IMeetingPlatformRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<MeetingPlatformDto>> HandleAsync(UpdateMeetingPlatformCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<MeetingPlatformDto>.Failure("Invalid tenant information");
        }

        var existing = await _repository.GetByIdAsync(request.Id, Guid.Parse(tenantId));
        if (existing == null)
        {
            return ValueDataResponse<MeetingPlatformDto>.Failure("Meeting platform not found");
        }

        // Check if platform code is being changed and if new code already exists
        if (!string.Equals(existing.PlatformCode, request.Request.PlatformCode, StringComparison.OrdinalIgnoreCase))
        {
            var duplicateCode = await _repository.GetByPlatformCodeAsync(request.Request.PlatformCode, Guid.Parse(tenantId));
            if (duplicateCode != null && duplicateCode.Id != request.Id)
            {
                return ValueDataResponse<MeetingPlatformDto>.Failure("Platform code already exists");
            }
        }

        existing.PlatformCode = request.Request.PlatformCode;
        existing.Name = request.Request.Name;
        existing.PlatformType = request.Request.PlatformType;
        existing.Description = request.Request.Description;
        existing.MeetingLink = request.Request.MeetingLink;
        existing.Status = request.Request.Status;
        existing.ExternalCategoryId = request.Request.ExternalCategoryId;
        existing.IsActive = request.Request.IsActive;
        existing.DisplayOrder = request.Request.DisplayOrder;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.UpdatedBy = userId;

        var updated = await _repository.UpdateAsync(existing);

        var dto = new MeetingPlatformDto
        {
            Id = updated.Id,
            PlatformCode = updated.PlatformCode,
            Name = updated.Name,
            PlatformType = updated.PlatformType,
            Description = updated.Description,
            MeetingLink = updated.MeetingLink,
            Status = updated.Status,
            ExternalCategoryId = updated.ExternalCategoryId,
            IsActive = updated.IsActive,
            DisplayOrder = updated.DisplayOrder,
            TenantId = Guid.TryParse(updated.TenantId, out var tid) ? tid : Guid.Empty,
            PlantLocationId = Guid.TryParse(updated.PlantLocationId, out var plid) ? plid : null,
            CreatedAt = updated.CreatedAt,
            CreatedBy = updated.CreatedBy,
            UpdatedAt = updated.UpdatedAt,
            UpdatedBy = updated.UpdatedBy,
            Rooms = new List<RoomDto>()
        };

        return ValueDataResponse<MeetingPlatformDto>.Success(dto, "Meeting platform updated successfully");
    }
}
