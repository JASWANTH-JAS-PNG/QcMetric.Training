using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Commands;

public class DeleteTrainingAssignmentCommandHandler : ICommandHandler<DeleteTrainingAssignmentCommand, DataResponse>
{
    private readonly ITrainingAssignmentRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public DeleteTrainingAssignmentCommandHandler(
        ITrainingAssignmentRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<DataResponse> HandleAsync(DeleteTrainingAssignmentCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return new DataResponse { IsSuccess = false, EndUserMessage = "Invalid tenant information" };

        var tenantGuid = Guid.Parse(tenantId);
        var entity = await _repository.GetByIdAsync(request.Id, tenantGuid);
        if (entity == null)
            return new DataResponse { IsSuccess = false, EndUserMessage = "Assignment not found" };

        await _repository.DeleteAsync(request.Id, tenantGuid, userId);

        return new DataResponse
        {
            IsSuccess = true,
            EndUserMessage = "Assignment deleted successfully",
            AffectedRecords = 1
        };
    }
}
