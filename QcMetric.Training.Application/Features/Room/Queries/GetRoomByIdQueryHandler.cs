using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Room.Queries;

public class GetRoomByIdQueryHandler : IQueryHandler<GetRoomByIdQuery, ValueDataResponse<RoomDto>>
{
    private readonly IRoomRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetRoomByIdQueryHandler(
        IRoomRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<RoomDto>> HandleAsync(GetRoomByIdQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<RoomDto>.Failure("Invalid tenant information");
        }

        var entity = await _repository.GetByIdAsync(request.Id, Guid.Parse(tenantId));
        if (entity == null)
        {
            return ValueDataResponse<RoomDto>.Failure("Room not found");
        }

        var dto = new RoomDto
        {
            Id = entity.Id,
            RoomCode = entity.RoomCode,
            RoomName = entity.RoomName,
            RoomType = entity.RoomType,
            Building = entity.Building,
            Floor = entity.Floor,
            MaxCapacity = entity.MaxCapacity,
            Description = entity.Description,
            Facilities = entity.Facilities,
            Location = entity.Location,
            MeetingPlatformId = entity.MeetingPlatformId,
            IsActive = entity.IsActive,
            TenantId = Guid.TryParse(entity.TenantId, out var tid) ? tid : Guid.Empty,
            CreatedAt = entity.CreatedAt,
            CreatedBy = entity.CreatedBy,
            UpdatedAt = entity.UpdatedAt,
            UpdatedBy = entity.UpdatedBy
        };

        return ValueDataResponse<RoomDto>.Success(dto, "Room retrieved successfully");
    }
}
