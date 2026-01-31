using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.ExternalClientMaster.Queries;

public class GetAllExternalClientMastersQueryHandler : IQueryHandler<GetAllExternalClientMastersQuery, PaginatedListResponse<ExternalClientMasterDto>>
{
    private readonly IExternalClientMasterRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetAllExternalClientMastersQueryHandler(
        IExternalClientMasterRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<PaginatedListResponse<ExternalClientMasterDto>> HandleAsync(GetAllExternalClientMastersQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        
        if (string.IsNullOrEmpty(tenantId))
        {
            return PaginatedListResponse<ExternalClientMasterDto>.Failure("Invalid tenant information");
        }

        var (items, totalCount) = await _repository.GetAllAsync(
            Guid.Parse(tenantId), 
            request.Pagination, 
            request.SearchTerm, 
            request.Status);

        var dtos = items.Select(x => new ExternalClientMasterDto
        {
            Id = x.Id,
            ClientCode = x.ClientCode,
            ClientName = x.ClientName,
            ContactPerson = x.ContactPerson,
            ContactPersonDesignee = x.ContactPersonDesignee,
            Email = x.Email,
            Phone = x.Phone,
            PhoneCountryCode = x.PhoneCountryCode,
            Status = x.Status,
            TenantId = Guid.TryParse(x.TenantId, out var tid) ? tid : Guid.Empty,
            PlantLocationId = Guid.TryParse(x.PlantLocationId, out var plid) ? plid : null,
            CreatedAt = x.CreatedAt,
            CreatedBy = x.CreatedBy,
            UpdatedAt = x.UpdatedAt,
            UpdatedBy = x.UpdatedBy
        }).ToList();

        return PaginatedListResponse<ExternalClientMasterDto>.Success(dtos, request.Pagination.PageIndex, request.Pagination.PageSize, totalCount, "External client masters retrieved successfully");
    }
}
