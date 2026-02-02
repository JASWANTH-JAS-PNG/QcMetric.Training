using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.Room.Commands;

public class CreateRoomCommandHandler : ICommandHandler<CreateRoomCommand, ValueDataResponse<RoomDto>>
{
    private readonly IRoomRepository _repository;
    private readonly IMeetingPlatformRepository _meetingPlatformRepository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public CreateRoomCommandHandler(
        IRoomRepository repository,
        IMeetingPlatformRepository meetingPlatformRepository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _meetingPlatformRepository = meetingPlatformRepository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<RoomDto>> HandleAsync(CreateRoomCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        var plantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<RoomDto>.Failure("Invalid tenant information");
        }

        // Verify meeting platform exists
        var meetingPlatform = await _meetingPlatformRepository.GetByIdAsync(request.Request.MeetingPlatformId, Guid.Parse(tenantId));
        if (meetingPlatform == null)
        {
            return ValueDataResponse<RoomDto>.Failure("Meeting platform not found");
        }

        // Check if room code already exists
        var existingRoom = await _repository.GetByRoomCodeAsync(request.Request.RoomCode, Guid.Parse(tenantId));
        if (existingRoom != null)
        {
            return ValueDataResponse<RoomDto>.Failure("Room code already exists");
        }

        var entity = new Domain.Entities.Room
        {
            Id = Guid.NewGuid(),
            RoomCode = request.Request.RoomCode,
            RoomName = request.Request.RoomName,
            RoomType = request.Request.RoomType,
            Building = request.Request.Building,
            Floor = request.Request.Floor,
            MaxCapacity = request.Request.MaxCapacity,
            Description = request.Request.Description,
            Facilities = request.Request.Facilities,
            Location = request.Request.Location,
            MeetingPlatformId = request.Request.MeetingPlatformId,
            IsActive = request.Request.IsActive,
            TenantId = tenantId,
            PlantLocationId = plantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            IsDeleted = false
        };

        var created = await _repository.AddAsync(entity);

        var dto = new RoomDto
        {
            Id = created.Id,
            RoomCode = created.RoomCode,
            RoomName = created.RoomName,
            RoomType = created.RoomType,
            Building = created.Building,
            Floor = created.Floor,
            MaxCapacity = created.MaxCapacity,
            Description = created.Description,
            Facilities = created.Facilities,
            Location = created.Location,
            MeetingPlatformId = created.MeetingPlatformId,
            IsActive = created.IsActive,
            TenantId = Guid.TryParse(created.TenantId, out var tid) ? tid : Guid.Empty,
            CreatedAt = created.CreatedAt,
            CreatedBy = created.CreatedBy,
            UpdatedAt = created.UpdatedAt,
            UpdatedBy = created.UpdatedBy
        };

        return ValueDataResponse<RoomDto>.Success(dto, "Room created successfully");
    }
}
