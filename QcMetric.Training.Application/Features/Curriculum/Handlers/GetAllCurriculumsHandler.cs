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
        // Tenant isolation and soft-delete are handled by ApplicationDbContext global query filter
        var data = await _repo.GetAllAsync();

        return data.Select(c => new CurriculumDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            CurriculumCode = c.CurriculumCode,
            VersionNumber = c.versionNumber,
            Status = c.status,
            TrainingCount = c.CurriculumTrainings.Count,
            CreatedAt = c.CreatedAt,
            CreatedBy = c.CreatedBy,
            UpdatedAt = c.UpdatedAt,
            UpdatedBy = c.UpdatedBy,
            Trainings = new List<TrainingWithSequenceDto>()
            //Trainings = c.CurriculumTrainings
            //    .OrderBy(ct => ct.SequenceNumber)
            //    .Select(ct => new TrainingWithSequenceDto
            //    {
            //        CurriculumTrainingId = ct.Id,
            //        TrainingId = ct.TrainingId,
            //        Name = ct.Training.Title,
            //        SequenceNumber = ct.SequenceNumber,
            //        TrainingType = ct.TrainingType,
            //        WaitingPeriodValue = ct.WaitingPeriodValue,
            //        WaitingPeriodUnit = ct.WaitingPeriodUnit
            //    }).ToList()
        }).ToList();
    }
}
