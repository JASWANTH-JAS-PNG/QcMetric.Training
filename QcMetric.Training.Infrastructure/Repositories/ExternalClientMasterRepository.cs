using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Shared.Common;

namespace QcMetric.Training.Infrastructure.Repositories;

public class ExternalClientMasterRepository : IExternalClientMasterRepository
{
    private readonly ApplicationDbContext _context;

    public ExternalClientMasterRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ExternalClientMaster> AddAsync(ExternalClientMaster entity)
    {
        await _context.ExternalClientMasters.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ExternalClientMaster> UpdateAsync(ExternalClientMaster entity)
    {
        _context.ExternalClientMasters.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id, Guid tenantId, string deletedBy)
    {
        var tenantIdStr = tenantId.ToString();
        var entity = await _context.ExternalClientMasters
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
        
        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.DeletedBy = deletedBy;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<ExternalClientMaster?> GetByIdAsync(Guid id, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.ExternalClientMasters
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<ExternalClientMaster?> GetByClientCodeAsync(string clientCode, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.ExternalClientMasters
            .FirstOrDefaultAsync(x => x.ClientCode == clientCode && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<(IEnumerable<ExternalClientMaster> Items, int TotalCount)> GetAllAsync(
        Guid tenantId, 
        PaginationParameters pagination, 
        string? searchTerm = null, 
        string? status = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.ExternalClientMasters
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.ClientCode.Contains(searchTerm) ||
                x.ClientName.Contains(searchTerm) ||
                (x.ContactPerson != null && x.ContactPerson.Contains(searchTerm)) ||
                (x.Email != null && x.Email.Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((pagination.PageIndex - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
