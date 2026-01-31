using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.ExternalClientMaster.Commands;

public class CreateExternalClientMasterCommandHandler : ICommandHandler<CreateExternalClientMasterCommand, ValueDataResponse<ExternalClientMasterDto>>
{
    private readonly IExternalClientMasterRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public CreateExternalClientMasterCommandHandler(
        IExternalClientMasterRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<ExternalClientMasterDto>> HandleAsync(CreateExternalClientMasterCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        var plantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty;
        
        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<ExternalClientMasterDto>.Failure("Invalid tenant information");
        }

        // Check if client code already exists
        var existingClient = await _repository.GetByClientCodeAsync(request.Request.ClientCode, Guid.Parse(tenantId));
        if (existingClient != null)
        {
            return ValueDataResponse<ExternalClientMasterDto>.Failure("Client code already exists");
        }

        var entity = new Domain.Entities.ExternalClientMaster
        {
            Id = Guid.NewGuid(),
            ClientCode = request.Request.ClientCode,
            ClientName = request.Request.ClientName,
            ContactPerson = request.Request.ContactPerson,
            ContactPersonDesignee = request.Request.ContactPersonDesignee,
            Email = request.Request.Email,
            Phone = request.Request.Phone,
            PhoneCountryCode = request.Request.PhoneCountryCode,
            Status = request.Request.Status,
            TenantId = tenantId,
            PlantLocationId = plantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            IsDeleted = false
        };

        var created = await _repository.AddAsync(entity);

        var dto = new ExternalClientMasterDto
        {
            Id = created.Id,
            ClientCode = created.ClientCode,
            ClientName = created.ClientName,
            ContactPerson = created.ContactPerson,
            ContactPersonDesignee = created.ContactPersonDesignee,
            Email = created.Email,
            Phone = created.Phone,
            PhoneCountryCode = created.PhoneCountryCode,
            Status = created.Status,
            TenantId = Guid.TryParse(created.TenantId, out var tid) ? tid : Guid.Empty,
            PlantLocationId = Guid.TryParse(created.PlantLocationId, out var plid) ? plid : null,
            CreatedAt = created.CreatedAt,
            CreatedBy = created.CreatedBy,
            UpdatedAt = created.UpdatedAt,
            UpdatedBy = created.UpdatedBy
        };

        return ValueDataResponse<ExternalClientMasterDto>.Success(dto, "External client master created successfully");
    }
}
