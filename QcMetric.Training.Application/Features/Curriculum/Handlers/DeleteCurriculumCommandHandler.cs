using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Curriculums.Commands;

namespace QcMetric.Training.Application.Features.Curriculums.Handlers;

public class DeleteCurriculumCommandHandler : ICommandHandler<DeleteCurriculumCommand, bool>
{
    private readonly ICurriculumRepository _repo;

    public DeleteCurriculumCommandHandler(ICurriculumRepository repo)
    {
        _repo = repo;
    }

    public async Task<bool> HandleAsync(DeleteCurriculumCommand request, CancellationToken cancellationToken = default)
    {
        var curriculum = await _repo.GetByIdAsync(request.Id);
        
        if (curriculum == null)
            return false;

        _repo.Delete(curriculum);
        await _repo.SaveChangesAsync();

        return true;
    }
}
