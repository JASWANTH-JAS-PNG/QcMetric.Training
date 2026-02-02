using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.MeetingPlatform.Queries;

public class GetMeetingPlatformByIdQueryHandler : IQueryHandler<GetMeetingPlatformByIdQuery, ValueDataResponse<MeetingPlatformDto>>
{
    private readonly IMeetingPlatformRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetMeetingPlatformByIdQueryHandler(
        IMeetingPlatformRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<MeetingPlatformDto>> HandleAsync(GetMeetingPlatformByIdQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<MeetingPlatformDto>.Failure("Invalid tenant information");
        }

        var entity = await _repository.GetByIdAsync(request.Id, Guid.Parse(tenantId));
        if (entity == null)
        {
            return ValueDataResponse<MeetingPlatformDto>.Failure("Meeting platform not found");
        }

        var dto = new MeetingPlatformDto
        {
            Id = entity.Id,
            PlatformCode = entity.PlatformCode,
            Name = entity.Name,
            PlatformType = entity.PlatformType,
            Description = entity.Description,
            MeetingLink = entity.MeetingLink,
            Status = entity.Status,
            ExternalCategoryId = entity.ExternalCategoryId,
            IsActive = entity.IsActive,
            DisplayOrder = entity.DisplayOrder,
            TenantId = Guid.TryParse(entity.TenantId, out var tid) ? tid : Guid.Empty,
            PlantLocationId = Guid.TryParse(entity.PlantLocationId, out var plid) ? plid : null,
            CreatedAt = entity.CreatedAt,
            CreatedBy = entity.CreatedBy,
            UpdatedAt = entity.UpdatedAt,
            UpdatedBy = entity.UpdatedBy,
            Rooms = entity.Rooms?.Select(r => new RoomDto
            {
                Id = r.Id,
                RoomCode = r.RoomCode,
                RoomName = r.RoomName,
                RoomType = r.RoomType,
                Building = r.Building,
                Floor = r.Floor,
                MaxCapacity = r.MaxCapacity,
                Description = r.Description,
                Facilities = r.Facilities,
                Location = r.Location,
                MeetingPlatformId = r.MeetingPlatformId,
                IsActive = r.IsActive,
                TenantId = Guid.TryParse(r.TenantId, out var rtid) ? rtid : Guid.Empty,
                CreatedAt = r.CreatedAt,
                CreatedBy = r.CreatedBy,
                UpdatedAt = r.UpdatedAt,
                UpdatedBy = r.UpdatedBy
            }).ToList() ?? new List<RoomDto>()
        };

        return ValueDataResponse<MeetingPlatformDto>.Success(dto, "Meeting platform retrieved successfully");
    }
}
