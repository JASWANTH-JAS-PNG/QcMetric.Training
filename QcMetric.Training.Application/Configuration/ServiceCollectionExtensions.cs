using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.Products.Handlers;
using QcMetric.Training.Application.Features.Products.Commands;
using QcMetric.Training.Application.Features.Products.Queries;
using QcMetric.Training.Application.Features.ExternalClientMaster.Commands;
using QcMetric.Training.Application.Features.ExternalClientMaster.Queries;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Configuration;

/// <summary>
/// Dependency Injection configuration for Application layer
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register Dispatchers (custom, not platform)
        services.AddScoped<Common.Dispatchers.ICommandDispatcher, CommandDispatcher>();
        services.AddScoped<Common.Dispatchers.IQueryDispatcher, QueryDispatcher>();

        // Register Validators
        services.AddValidatorsFromAssembly(typeof(ServiceCollectionExtensions).Assembly);

        // Register Command Handlers (platform interfaces)
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<CreateProductCommand, Guid>, CreateProductCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateProductCommand, bool>, UpdateProductCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<DeleteProductCommand, bool>, DeleteProductCommandHandler>();

        // Register Query Handlers (platform interfaces)
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetAllProductsQuery, List<ProductDto>>, GetAllProductsQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetProductByIdQuery, ProductDto?>, GetProductByIdQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetProductsPaginatedQuery, PaginatedListResponse<ProductDto>>, GetProductsPaginatedQueryHandler>();

        // Register ExternalClientMaster Command Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<CreateExternalClientMasterCommand, ValueDataResponse<ExternalClientMasterDto>>, CreateExternalClientMasterCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateExternalClientMasterCommand, ValueDataResponse<ExternalClientMasterDto>>, UpdateExternalClientMasterCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<DeleteExternalClientMasterCommand, DataResponse>, DeleteExternalClientMasterCommandHandler>();

        // Register ExternalClientMaster Query Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetAllExternalClientMastersQuery, PaginatedListResponse<ExternalClientMasterDto>>, GetAllExternalClientMastersQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetExternalClientMasterByIdQuery, ValueDataResponse<ExternalClientMasterDto>>, GetExternalClientMasterByIdQueryHandler>();

        // Register AutoMapper (if needed)
        // services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);

        return services;
    }
}
