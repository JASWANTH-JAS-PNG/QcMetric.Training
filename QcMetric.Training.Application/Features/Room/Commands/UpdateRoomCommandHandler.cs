using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.Room.Commands;

public class UpdateRoomCommandHandler : ICommandHandler<UpdateRoomCommand, ValueDataResponse<RoomDto>>
{
    private readonly IRoomRepository _repository;
    private readonly IMeetingPlatformRepository _meetingPlatformRepository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public UpdateRoomCommandHandler(
        IRoomRepository repository,
        IMeetingPlatformRepository meetingPlatformRepository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _meetingPlatformRepository = meetingPlatformRepository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<RoomDto>> HandleAsync(UpdateRoomCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<RoomDto>.Failure("Invalid tenant information");
        }

        var existing = await _repository.GetByIdAsync(request.Id, Guid.Parse(tenantId));
        if (existing == null)
        {
            return ValueDataResponse<RoomDto>.Failure("Room not found");
        }

        // Verify meeting platform exists
        var meetingPlatform = await _meetingPlatformRepository.GetByIdAsync(request.Request.MeetingPlatformId, Guid.Parse(tenantId));
        if (meetingPlatform == null)
        {
            return ValueDataResponse<RoomDto>.Failure("Meeting platform not found");
        }

        // Check if room code is being changed and if new code already exists
        if (!string.Equals(existing.RoomCode, request.Request.RoomCode, StringComparison.OrdinalIgnoreCase))
        {
            var duplicateCode = await _repository.GetByRoomCodeAsync(request.Request.RoomCode, Guid.Parse(tenantId));
            if (duplicateCode != null && duplicateCode.Id != request.Id)
            {
                return ValueDataResponse<RoomDto>.Failure("Room code already exists");
            }
        }

        existing.RoomCode = request.Request.RoomCode;
        existing.RoomName = request.Request.RoomName;
        existing.RoomType = request.Request.RoomType;
        existing.Building = request.Request.Building;
        existing.Floor = request.Request.Floor;
        existing.MaxCapacity = request.Request.MaxCapacity;
        existing.Description = request.Request.Description;
        existing.Facilities = request.Request.Facilities;
        existing.Location = request.Request.Location;
        existing.MeetingPlatformId = request.Request.MeetingPlatformId;
        existing.IsActive = request.Request.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.UpdatedBy = userId;

        var updated = await _repository.UpdateAsync(existing);

        var dto = new RoomDto
        {
            Id = updated.Id,
            RoomCode = updated.RoomCode,
            RoomName = updated.RoomName,
            RoomType = updated.RoomType,
            Building = updated.Building,
            Floor = updated.Floor,
            MaxCapacity = updated.MaxCapacity,
            Description = updated.Description,
            Facilities = updated.Facilities,
            Location = updated.Location,
            MeetingPlatformId = updated.MeetingPlatformId,
            IsActive = updated.IsActive,
            TenantId = Guid.TryParse(updated.TenantId, out var tid) ? tid : Guid.Empty,
            CreatedAt = updated.CreatedAt,
            CreatedBy = updated.CreatedBy,
            UpdatedAt = updated.UpdatedAt,
            UpdatedBy = updated.UpdatedBy
        };

        return ValueDataResponse<RoomDto>.Success(dto, "Room updated successfully");
    }
}
