using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Room.Queries;

public class GetRoomsByMeetingPlatformQueryHandler : IQueryHandler<GetRoomsByMeetingPlatformQuery, ValueDataResponse<List<RoomDto>>>
{
    private readonly IRoomRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetRoomsByMeetingPlatformQueryHandler(
        IRoomRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<List<RoomDto>>> HandleAsync(GetRoomsByMeetingPlatformQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<List<RoomDto>>.Failure("Invalid tenant information");
        }

        var items = await _repository.GetByMeetingPlatformIdAsync(request.MeetingPlatformId, Guid.Parse(tenantId), request.IsActive);

        var dtos = items.Select(x => new RoomDto
        {
            Id = x.Id,
            RoomCode = x.RoomCode,
            RoomName = x.RoomName,
            RoomType = x.RoomType,
            Building = x.Building,
            Floor = x.Floor,
            MaxCapacity = x.MaxCapacity,
            Description = x.Description,
            Facilities = x.Facilities,
            Location = x.Location,
            MeetingPlatformId = x.MeetingPlatformId,
            IsActive = x.IsActive,
            TenantId = Guid.TryParse(x.TenantId, out var tid) ? tid : Guid.Empty,
            CreatedAt = x.CreatedAt,
            CreatedBy = x.CreatedBy,
            UpdatedAt = x.UpdatedAt,
            UpdatedBy = x.UpdatedBy
        }).ToList();

        return ValueDataResponse<List<RoomDto>>.Success(dtos, "Rooms retrieved successfully");
    }
}
