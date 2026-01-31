using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.ExternalClientMaster.Commands;

public class UpdateExternalClientMasterCommandHandler : ICommandHandler<UpdateExternalClientMasterCommand, ValueDataResponse<ExternalClientMasterDto>>
{
    private readonly IExternalClientMasterRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public UpdateExternalClientMasterCommandHandler(
        IExternalClientMasterRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<ExternalClientMasterDto>> HandleAsync(UpdateExternalClientMasterCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        
        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<ExternalClientMasterDto>.Failure("Invalid tenant information");
        }

        var entity = await _repository.GetByIdAsync(request.Id, Guid.Parse(tenantId));
        if (entity == null)
        {
            return ValueDataResponse<ExternalClientMasterDto>.Failure("External client master not found");
        }

        // Check if client code already exists for another record
        var existingClient = await _repository.GetByClientCodeAsync(request.Request.ClientCode, Guid.Parse(tenantId));
        if (existingClient != null && existingClient.Id != request.Id)
        {
            return ValueDataResponse<ExternalClientMasterDto>.Failure("Client code already exists");
        }

        entity.ClientCode = request.Request.ClientCode;
        entity.ClientName = request.Request.ClientName;
        entity.ContactPerson = request.Request.ContactPerson;
        entity.ContactPersonDesignee = request.Request.ContactPersonDesignee;
        entity.Email = request.Request.Email;
        entity.Phone = request.Request.Phone;
        entity.PhoneCountryCode = request.Request.PhoneCountryCode;
        entity.Status = request.Request.Status;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = userId;

        var updated = await _repository.UpdateAsync(entity);

        var dto = new ExternalClientMasterDto
        {
            Id = updated.Id,
            ClientCode = updated.ClientCode,
            ClientName = updated.ClientName,
            ContactPerson = updated.ContactPerson,
            ContactPersonDesignee = updated.ContactPersonDesignee,
            Email = updated.Email,
            Phone = updated.Phone,
            PhoneCountryCode = updated.PhoneCountryCode,
            Status = updated.Status,
            TenantId = Guid.TryParse(updated.TenantId, out var tid) ? tid : Guid.Empty,
            PlantLocationId = Guid.TryParse(updated.PlantLocationId, out var plid) ? plid : null,
            CreatedAt = updated.CreatedAt,
            CreatedBy = updated.CreatedBy,
            UpdatedAt = updated.UpdatedAt,
            UpdatedBy = updated.UpdatedBy
        };

        return ValueDataResponse<ExternalClientMasterDto>.Success(dto, "External client master updated successfully");
    }
}
