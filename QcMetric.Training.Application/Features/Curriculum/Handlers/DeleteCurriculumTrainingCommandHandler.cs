using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Curriculums.Commands;

namespace QcMetric.Training.Application.Features.Curriculums.Handlers;

public class DeleteCurriculumTrainingCommandHandler : ICommandHandler<DeleteCurriculumTrainingCommand, bool>
{
    private readonly ICurriculumRepository _repo;
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly ILogger<DeleteCurriculumTrainingCommandHandler> _logger;

    public DeleteCurriculumTrainingCommandHandler(
        ICurriculumRepository repo,
        ITenantContextAccessor tenantAccessor,
        ILogger<DeleteCurriculumTrainingCommandHandler> logger)
    {
        _repo = repo;
        _tenantAccessor = tenantAccessor;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(DeleteCurriculumTrainingCommand request, CancellationToken cancellationToken = default)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";

        _logger.LogInformation(
            "Soft-deleting CurriculumTraining {CurriculumTrainingId} from Curriculum {CurriculumId} by {UserId}",
            request.CurriculumTrainingId, request.CurriculumId, userId);

        var deleted = await _repo.SoftDeleteCurriculumTrainingAsync(
            request.CurriculumId,
            request.CurriculumTrainingId,
            userId,
            cancellationToken);

        if (!deleted)
            _logger.LogWarning(
                "CurriculumTraining {CurriculumTrainingId} not found in Curriculum {CurriculumId}",
                request.CurriculumTrainingId, request.CurriculumId);

        return deleted;
    }
}
