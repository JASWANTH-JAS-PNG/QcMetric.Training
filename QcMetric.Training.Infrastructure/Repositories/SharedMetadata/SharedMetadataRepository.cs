using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Infrastructure.Services;
using QcMetric.Training.Shared.DTOs.SharedMetadata;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace QcMetric.Training.Infrastructure.Repositories.SharedMetadata;

public class SharedMetadataRepository : ISharedMetadataRepository
{
    private readonly ITenantConnectionResolver _connectionResolver;
    private readonly IUserNameEnricher _userNameEnricher;
    private readonly ILogger<SharedMetadataRepository> _logger;

    public SharedMetadataRepository(
        ITenantConnectionResolver connectionResolver,
        IUserNameEnricher userNameEnricher,
        ILogger<SharedMetadataRepository> logger)
    {
        _connectionResolver = connectionResolver;
        _userNameEnricher = userNameEnricher;
        _logger = logger;
    }

    private string GetConnectionString() => _connectionResolver.GetTenantConnectionString();

    public async Task<List<DocumentTypeDto>> GetAllDocumentTypesAsync(bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                dt.Id,
                dt.Name,
                dt.Code,
                dt.Description,
                dt.DocumentCategoryId,
                dc.Name AS DocumentCategoryName,
                dt.IsActive,
                dt.DisplayOrder,
                dt.CreatedAt,
                dt.CreatedBy,
                dt.UpdatedAt,
                dt.UpdatedBy
            FROM qcm_shared_DocumentTypes dt
            LEFT JOIN qcm_shared_DocumentCategories dc ON dt.DocumentCategoryId = dc.Id
            WHERE (@IsActive IS NULL OR dt.IsActive = @IsActive)
            ORDER BY dt.DisplayOrder, dt.Name";

        using var connection = new SqlConnection(GetConnectionString());
        var dtos = (await connection.QueryAsync<DocumentTypeDto>(sql, new { IsActive = isActive })).ToList();

        // Enrich with user names
        await _userNameEnricher.EnrichAsync(dtos, cfg => cfg
            .User("CreatedBy", "CreatedByName")
            .User("UpdatedBy", "UpdatedByName"));

        return dtos;
    }

    public async Task<DocumentTypeDto?> GetDocumentTypeByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                dt.Id,
                dt.Name,
                dt.Code,
                dt.Description,
                dt.DocumentCategoryId,
                dc.Name AS DocumentCategoryName,
                dt.IsActive,
                dt.DisplayOrder,
                dt.CreatedAt,
                dt.CreatedBy,
                dt.UpdatedAt,
                dt.UpdatedBy
            FROM qcm_shared_DocumentTypes dt
            LEFT JOIN qcm_shared_DocumentCategories dc ON dt.DocumentCategoryId = dc.Id
            WHERE dt.Id = @Id";

        using var connection = new SqlConnection(GetConnectionString());
        var dto = await connection.QueryFirstOrDefaultAsync<DocumentTypeDto>(sql, new { Id = id });

        if (dto != null)
        {
            await _userNameEnricher.EnrichAsync(dto, cfg => cfg
                .User("CreatedBy", "CreatedByName")
                .User("UpdatedBy", "UpdatedByName"));
        }

        return dto;
    }

    public async Task<List<DocumentCategoryDto>> GetAllDocumentCategoriesAsync(bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                Id,
                Name,
                Code,
                Description,
                IconName,
                ColorCode,
                IsActive,
                DisplayOrder,
                CreatedAt,
                CreatedBy,
                UpdatedAt,
                UpdatedBy
            FROM qcm_shared_DocumentCategories
            WHERE (@IsActive IS NULL OR IsActive = @IsActive)
            ORDER BY DisplayOrder, Name";

        using var connection = new SqlConnection(GetConnectionString());
        var dtos = (await connection.QueryAsync<DocumentCategoryDto>(sql, new { IsActive = isActive })).ToList();

        await _userNameEnricher.EnrichAsync(dtos, cfg => cfg
            .User("CreatedBy", "CreatedByName")
            .User("UpdatedBy", "UpdatedByName"));

        return dtos;
    }

    public async Task<List<TrainingTypeDto>> GetAllTrainingTypesAsync(bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                tt.Id,
                tt.Name,
                tt.Code,
                tt.Description,
                tt.DocumentTypeId,
                dt.Name AS DocumentTypeName,
                tt.DeliveryMethod,
                tt.RequiresCertification,
                tt.ValidityPeriodDays,
                tt.IsActive,
                tt.DisplayOrder,
                tt.CreatedAt,
                tt.CreatedBy,
                tt.UpdatedAt,
                tt.UpdatedBy
            FROM qcm_shared_TrainingTypes tt
            LEFT JOIN qcm_shared_DocumentTypes dt ON tt.DocumentTypeId = dt.Id
            WHERE (@IsActive IS NULL OR tt.IsActive = @IsActive)
            ORDER BY tt.DisplayOrder, tt.Name";

        using var connection = new SqlConnection(GetConnectionString());
        var dtos = (await connection.QueryAsync<TrainingTypeDto>(sql, new { IsActive = isActive })).ToList();

        await _userNameEnricher.EnrichAsync(dtos, cfg => cfg
            .User("CreatedBy", "CreatedByName")
            .User("UpdatedBy", "UpdatedByName"));

        return dtos;
    }

    public async Task<List<PriorityLevelDto>> GetAllPriorityLevelsAsync(bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var sql = @"
            SELECT 
                Id,
                Name,
                Code,
                Description,
                Level,
                ColorCode,
                ResponseTimeHours,
                IsActive,
                DisplayOrder,
                CreatedAt,
                CreatedBy,
                UpdatedAt,
                UpdatedBy
            FROM qcm_shared_PriorityLevels
            WHERE (@IsActive IS NULL OR IsActive = @IsActive)
            ORDER BY DisplayOrder, Level";

        using var connection = new SqlConnection(GetConnectionString());
        var dtos = (await connection.QueryAsync<PriorityLevelDto>(sql, new { IsActive = isActive })).ToList();

        await _userNameEnricher.EnrichAsync(dtos, cfg => cfg
            .User("CreatedBy", "CreatedByName")
            .User("UpdatedBy", "UpdatedByName"));

        return dtos;
    }
}
