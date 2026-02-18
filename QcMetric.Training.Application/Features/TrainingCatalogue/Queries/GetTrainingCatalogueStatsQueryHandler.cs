using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.TrainingCatalogue.Queries;

public class GetTrainingCatalogueStatsQueryHandler : IQueryHandler<GetTrainingCatalogueStatsQuery, ValueDataResponse<TrainingCatalogueStatsDto>>
{
    private readonly ITrainingCatalogueRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetTrainingCatalogueStatsQueryHandler(
        ITrainingCatalogueRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingCatalogueStatsDto>> HandleAsync(
        GetTrainingCatalogueStatsQuery query, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return ValueDataResponse<TrainingCatalogueStatsDto>.Failure("Invalid tenant information");

        var stats = await _repository.GetStatsAsync(Guid.Parse(tenantId));

        return ValueDataResponse<TrainingCatalogueStatsDto>.Success(stats, "Training catalogue statistics retrieved successfully");
    }
}
