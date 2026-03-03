using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Curriculums.Queries;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Curriculums.Handlers;

public class GetAllCurriculumsHandler : IQueryHandler<GetAllCurriculumsQuery, List<CurriculumDto>>
{
    private readonly ICurriculumRepository _repo;

    public GetAllCurriculumsHandler(ICurriculumRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<CurriculumDto>> HandleAsync(GetAllCurriculumsQuery query, CancellationToken cancellationToken = default)
    {
        // Tenant isolation and soft-delete are handled by ApplicationDbContext global query filter
        // User name enrichment (CreatedByName, UpdatedByName) is handled by the repository
        return await _repo.GetAllDtosAsync(cancellationToken);
    }
}
