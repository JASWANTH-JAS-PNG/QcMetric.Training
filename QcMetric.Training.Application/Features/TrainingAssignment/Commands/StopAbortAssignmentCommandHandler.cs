using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Commands;

/// <summary>
/// Handles activating or deactivating an assignment with version tracking.
/// </summary>
public class ToggleAssignmentActiveCommandHandler : ICommandHandler<ToggleAssignmentActiveCommand, DataResponse>
{
    private readonly ITrainingAssignmentRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public ToggleAssignmentActiveCommandHandler(
        ITrainingAssignmentRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<DataResponse> HandleAsync(ToggleAssignmentActiveCommand command, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return new DataResponse { IsSuccess = false, EndUserMessage = "Invalid tenant information" };

        var req = command.Request;

        var success = await _repository.ToggleActiveAsync(
            command.Id, Guid.Parse(tenantId), req.IsActive, userId, req.Reason);

        if (!success)
            return new DataResponse { IsSuccess = false, EndUserMessage = "Assignment not found" };

        var action = req.IsActive ? "activated" : "deactivated";
        return new DataResponse
        {
            IsSuccess = true,
            EndUserMessage = $"Assignment {action} successfully",
            AffectedRecords = 1
        };
    }
}
