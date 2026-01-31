using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.ExternalClientMaster.Queries;

public class GetExternalClientMasterByIdQueryHandler : IQueryHandler<GetExternalClientMasterByIdQuery, ValueDataResponse<ExternalClientMasterDto>>
{
    private readonly IExternalClientMasterRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetExternalClientMasterByIdQueryHandler(
        IExternalClientMasterRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<ExternalClientMasterDto>> HandleAsync(GetExternalClientMasterByIdQuery request, CancellationToken cancellationToken)
    {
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

        var dto = new ExternalClientMasterDto
        {
            Id = entity.Id,
            ClientCode = entity.ClientCode,
            ClientName = entity.ClientName,
            ContactPerson = entity.ContactPerson,
            ContactPersonDesignee = entity.ContactPersonDesignee,
            Email = entity.Email,
            Phone = entity.Phone,
            PhoneCountryCode = entity.PhoneCountryCode,
            Status = entity.Status,
            TenantId = Guid.TryParse(entity.TenantId, out var tid) ? tid : Guid.Empty,
            PlantLocationId = Guid.TryParse(entity.PlantLocationId, out var plid) ? plid : null,
            CreatedAt = entity.CreatedAt,
            CreatedBy = entity.CreatedBy,
            UpdatedAt = entity.UpdatedAt,
            UpdatedBy = entity.UpdatedBy
        };

        return ValueDataResponse<ExternalClientMasterDto>.Success(dto, "External client master retrieved successfully");
    }
}
