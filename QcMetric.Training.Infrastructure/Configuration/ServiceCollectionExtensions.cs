using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Infrastructure.Repositories;
using QcMetric.Training.Infrastructure.Repositories.SharedMetadata;
using QcMetric.Training.Infrastructure.Services;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Platform.Security.Extensions;
using QcMetric.Platform.Security.Data;

namespace QcMetric.Training.Infrastructure.Configuration;

/// <summary>
/// Dependency Injection configuration for Infrastructure layer
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ⭐ Register Tenant DbContext Factory for dynamic per-tenant database connections
        // This uses the QcMetric Platform Security package to resolve connection strings
        // based on the logged-in user's tenant context (extracted from JWT claims)
        services.AddTenantDbContextFactory<ApplicationDbContext>();
        services.AddTenantDbContextFactory<SharedMetadataDbContext>();

        // ⭐ Register ApplicationDbContext for cases where DI needs it directly
        // This will use the QcMetric factory to create the context with tenant-specific connection
        services.AddScoped<ApplicationDbContext>(serviceProvider =>
        {
            var factory = serviceProvider.GetRequiredService<ITenantDbContextFactory<ApplicationDbContext>>();
            return factory.CreateDbContextAsync().GetAwaiter().GetResult();
        });

        // ⭐ Register SharedMetadataDbContext for cases where DI needs it directly
        services.AddScoped<SharedMetadataDbContext>(serviceProvider =>
        {
            var factory = serviceProvider.GetRequiredService<ITenantDbContextFactory<SharedMetadataDbContext>>();
            return factory.CreateDbContextAsync().GetAwaiter().GetResult();
        });

        // ⭐ Register BusinessSharedMetadataDbContext for UniversalMetadataEnricher
        // UniversalMetadataEnricher requires BusinessSharedMetadataDbContext in its constructor
        services.AddScoped<BusinessShared.Entities.BusinessSharedMetadataDbContext>(serviceProvider =>
        {
            var factory = serviceProvider.GetRequiredService<ITenantDbContextFactory<SharedMetadataDbContext>>();
            return factory.CreateDbContextAsync().GetAwaiter().GetResult();
        });

        // Register Repositories
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ISharedMetadataRepository, SharedMetadataRepository>();
        services.AddScoped<IExternalClientMasterRepository, ExternalClientMasterRepository>();
        services.AddScoped<IMeetingPlatformRepository, MeetingPlatformRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<ITrainingGroupRepository, TrainingGroupRepository>();
        services.AddScoped<IExamRepository, ExamRepository>();
        services.AddScoped<ICurriculumRepository, CurriculumRepository>();
        services.AddScoped<ICurriculumTrainingRepository, CurriculumTrainingRepository>();
       // services.AddScoped<ITrainingCategoryRepository, TrainingCategoryRepository>();
       // services.AddScoped<ITrainingSubCategoryRepository, TrainingSubCategoryRepository>();

        // ⭐ Tenant Connection Resolver - Centralized dynamic tenant connection string resolution
        services.AddScoped<ITenantConnectionResolver, TenantConnectionResolver>();

        // Database Migration Services
        services.AddScoped<DatabaseMigrationService>();
        services.AddScoped<IDynamicDatabaseMigrationService, DynamicDatabaseMigrationService>();

        // User Name Enricher - Centralized user information enrichment service
        services.AddScoped<IUserNameEnricher, UserNameEnricher>();

        // Register additional infrastructure services here
        // services.AddScoped<IBlobStorageService, BlobStorageService>();
        // services.AddScoped<IServiceBusPublisher, ServiceBusPublisher>();

        return services;
    }
}
