using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Curriculums.Queries;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Curriculums.Handlers;

public class GetCurriculumByIdQueryHandler : IQueryHandler<GetCurriculumByIdQuery, CurriculumDto?>
{
    private readonly ICurriculumRepository _repo;

    public GetCurriculumByIdQueryHandler(ICurriculumRepository repo)
    {
        _repo = repo;
    }

    public async Task<CurriculumDto?> HandleAsync(GetCurriculumByIdQuery query, CancellationToken cancellationToken = default)
    {
        // Tenant isolation and soft-delete are handled by ApplicationDbContext global query filter
        var curriculum = await _repo.GetByIdAsync(query.Id);

        if (curriculum == null)
            return null;

        return new CurriculumDto
        {
            Id = curriculum.Id,
            Name = curriculum.Name,
            Description = curriculum.Description,
            CurriculumCode = curriculum.CurriculumCode,
            VersionNumber = curriculum.versionNumber,
            Status = curriculum.status,
            TrainingCount = curriculum.CurriculumTrainings.Count,
            CreatedAt = curriculum.CreatedAt,
            CreatedBy = curriculum.CreatedBy,
            UpdatedAt = curriculum.UpdatedAt,
            UpdatedBy = curriculum.UpdatedBy,
            Trainings = curriculum.CurriculumTrainings
                .OrderBy(ct => ct.SequenceNumber)
                .Select(ct => new TrainingWithSequenceDto
                {
                    CurriculumTrainingId = ct.Id,
                    TrainingId = ct.TrainingId,
                    Name = ct.Training.Title,
                    SequenceNumber = ct.SequenceNumber,
                    TrainingType = ct.TrainingType,
                    WaitingPeriodValue = ct.WaitingPeriodValue,
                    WaitingPeriodUnit = ct.WaitingPeriodUnit
                }).ToList()
        };
    }
}
