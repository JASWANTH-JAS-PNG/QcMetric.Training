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
            Trainings = curriculum.CurriculumTrainings
                .OrderBy(ct => ct.SequenceNumber)
                .Select(ct => new TrainingWithSequenceDto
                {
                    TrainingId = ct.TrainingId,
                    Name = ct.Training.Name,
                    SequenceNumber = ct.SequenceNumber,
                    TrainingType = ct.TrainingType,
                    waitingPeriod = ct.waitingPeriod,
                    waitingPeriodTime = ct.waitingPeriodTime
                }).ToList()
        };
    }
}
