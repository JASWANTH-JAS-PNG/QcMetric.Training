using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.Common;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface IExternalClientMasterRepository
{
    Task<ExternalClientMaster> AddAsync(ExternalClientMaster entity);
    Task<ExternalClientMaster> UpdateAsync(ExternalClientMaster entity);
    Task DeleteAsync(Guid id, Guid tenantId, string deletedBy);
    Task<ExternalClientMaster?> GetByIdAsync(Guid id, Guid tenantId);
    Task<ExternalClientMaster?> GetByClientCodeAsync(string clientCode, Guid tenantId);
    Task<(IEnumerable<ExternalClientMaster> Items, int TotalCount)> GetAllAsync(
        Guid tenantId, 
        PaginationParameters pagination, 
        string? searchTerm = null, 
        string? status = null);
}
