using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Room.Queries;

public record GetRoomsByMeetingPlatformQuery(Guid MeetingPlatformId, bool? IsActive) : IQuery<ValueDataResponse<List<RoomDto>>>
{
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
