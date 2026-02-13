using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingGroup.Queries;

public class GetAllTrainingGroupsQueryHandler : IQueryHandler<GetAllTrainingGroupsQuery, PaginatedListResponse<TrainingGroupDto>>
{
    private readonly ITrainingGroupRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetAllTrainingGroupsQueryHandler(
        ITrainingGroupRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<PaginatedListResponse<TrainingGroupDto>> HandleAsync(GetAllTrainingGroupsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return PaginatedListResponse<TrainingGroupDto>.Failure("Invalid tenant information");
        }

        var (items, totalCount) = await _repository.GetAllWithUsersAsync(
            Guid.Parse(tenantId),
            request.Pagination,
            request.SearchTerm,
            request.GroupType,
            request.Status,
            request.IsActive);

        var dtos = items.Select(TrainingGroupMapper.ToDto).ToList();

        return PaginatedListResponse<TrainingGroupDto>.Success(dtos, request.Pagination.PageIndex, request.Pagination.PageSize, totalCount, "Training groups retrieved successfully");
    }
}
