using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Curriculums.Commands;

namespace QcMetric.Training.Application.Features.Curriculums.Handlers;

public class DeleteCurriculumCommandHandler : ICommandHandler<DeleteCurriculumCommand, bool>
{
    private readonly ICurriculumRepository _repo;
    private readonly ITenantContextAccessor _tenantAccessor;

    public DeleteCurriculumCommandHandler(
        ICurriculumRepository repo,
        ITenantContextAccessor tenantAccessor)
    {
        _repo = repo;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<bool> HandleAsync(DeleteCurriculumCommand request, CancellationToken cancellationToken = default)
    {
        // Tenant isolation handled by global query filter; only need userId for the audit trail
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";

        var curriculum = await _repo.GetByIdAsync(request.Id);
        if (curriculum == null)
            return false;

        await _repo.SoftDeleteAsync(request.Id, userId);
        await _repo.SaveChangesAsync();

        return true;
    }
}
