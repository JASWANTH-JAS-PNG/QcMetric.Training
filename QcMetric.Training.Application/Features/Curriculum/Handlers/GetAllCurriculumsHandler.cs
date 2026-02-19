using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Curriculums.Queries;
using QcMetric.Training.Shared.DTOs;
using System.Linq;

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
        var data = await _repo.GetAllAsync();

        return data.Select(c => new CurriculumDto
        {
            Id = c.Id,
            Name = c.Name,
            CurriculumCode = c.CurriculumCode,
            TrainingCount = c.CurriculumTrainings.Count,
            Trainings = c.CurriculumTrainings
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
        }).ToList();
    }
}
