using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.MeetingPlatform.Queries;

public class GetAllMeetingPlatformsQueryHandler : IQueryHandler<GetAllMeetingPlatformsQuery, PaginatedListResponse<MeetingPlatformDto>>
{
    private readonly IMeetingPlatformRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetAllMeetingPlatformsQueryHandler(
        IMeetingPlatformRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<PaginatedListResponse<MeetingPlatformDto>> HandleAsync(GetAllMeetingPlatformsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return PaginatedListResponse<MeetingPlatformDto>.Failure("Invalid tenant information");
        }

        var (items, totalCount) = await _repository.GetAllWithRoomsAsync(
            Guid.Parse(tenantId),
            request.Pagination,
            request.SearchTerm,
            request.IsActive);

        var dtos = items.Select(x => new MeetingPlatformDto
        {
            Id = x.Id,
            PlatformCode = x.PlatformCode,
            Name = x.Name,
            PlatformType = x.PlatformType,
            Description = x.Description,
            MeetingLink = x.MeetingLink,
            Status = x.Status,
            ExternalCategoryId = x.ExternalCategoryId,
            IsActive = x.IsActive,
            DisplayOrder = x.DisplayOrder,
            TenantId = Guid.TryParse(x.TenantId, out var tid) ? tid : Guid.Empty,
            PlantLocationId = Guid.TryParse(x.PlantLocationId, out var plid) ? plid : null,
            CreatedAt = x.CreatedAt,
            CreatedBy = x.CreatedBy,
            UpdatedAt = x.UpdatedAt,
            UpdatedBy = x.UpdatedBy,
            Rooms = x.Rooms?.Select(r => new RoomDto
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
        }).ToList();

        return PaginatedListResponse<MeetingPlatformDto>.Success(dtos, request.Pagination.PageIndex, request.Pagination.PageSize, totalCount, "Meeting platforms retrieved successfully");
    }
}
