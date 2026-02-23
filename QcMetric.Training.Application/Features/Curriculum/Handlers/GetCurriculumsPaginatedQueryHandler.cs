using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Curriculums.Queries;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.Curriculums.Handlers;

/// <summary>
/// Handler for getting paginated curriculums
/// </summary>
public class GetCurriculumsPaginatedQueryHandler : IQueryHandler<GetCurriculumsPaginatedQuery, PaginatedListResponse<CurriculumDto>>
{
    private readonly ICurriculumRepository _repo;
    private readonly ILogger<GetCurriculumsPaginatedQueryHandler> _logger;

    public GetCurriculumsPaginatedQueryHandler(
        ICurriculumRepository repo,
        ILogger<GetCurriculumsPaginatedQueryHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<PaginatedListResponse<CurriculumDto>> HandleAsync(
        GetCurriculumsPaginatedQuery query,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Retrieving paginated curriculums: Page {PageIndex}, Size {PageSize}, Search: {SearchTerm}",
            query.PageIndex, query.PageSize, query.SearchTerm);

        var (items, totalCount) = await _repo.GetPaginatedAsync(
            query.PageIndex,
            query.PageSize,
            query.SearchTerm,
            cancellationToken);

        _logger.LogInformation("Retrieved {Count} curriculums (Total: {TotalCount})", items.Count, totalCount);

        return PaginatedListResponse<CurriculumDto>.Success(
            items,
            query.PageIndex,
            query.PageSize,
            totalCount,
            "Curriculums retrieved successfully");
    }
}
