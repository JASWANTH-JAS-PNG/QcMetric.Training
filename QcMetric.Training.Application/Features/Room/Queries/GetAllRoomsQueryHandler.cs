using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.Room.Queries;

public class GetAllRoomsQueryHandler : IQueryHandler<GetAllRoomsQuery, PaginatedListResponse<RoomDto>>
{
    private readonly IRoomRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetAllRoomsQueryHandler(
        IRoomRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<PaginatedListResponse<RoomDto>> HandleAsync(GetAllRoomsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return PaginatedListResponse<RoomDto>.Failure("Invalid tenant information");
        }

        var (items, totalCount) = await _repository.GetAllAsync(
            Guid.Parse(tenantId),
            request.Pagination,
            request.SearchTerm,
            request.MeetingPlatformId,
            request.IsActive);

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

        return PaginatedListResponse<RoomDto>.Success(dtos, request.Pagination.PageIndex, request.Pagination.PageSize, totalCount, "Rooms retrieved successfully");
    }
}
