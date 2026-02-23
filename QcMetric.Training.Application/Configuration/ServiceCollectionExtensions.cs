using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.Products.Handlers;
using QcMetric.Training.Application.Features.Products.Commands;
using QcMetric.Training.Application.Features.Products.Queries;
using QcMetric.Training.Application.Features.ExternalClientMaster.Commands;
using QcMetric.Training.Application.Features.ExternalClientMaster.Queries;
using QcMetric.Training.Application.Features.MeetingPlatform.Commands;
using QcMetric.Training.Application.Features.MeetingPlatform.Queries;
using QcMetric.Training.Application.Features.Room.Commands;
using QcMetric.Training.Application.Features.Room.Queries;
using QcMetric.Training.Application.Features.TrainingGroup.Commands;
using QcMetric.Training.Application.Features.TrainingGroup.Queries;
using QcMetric.Training.Application.Features.Exam.Commands;
using QcMetric.Training.Application.Features.Exam.Queries;
using QcMetric.Training.Application.Features.TrainingCatalogue.Commands;
using QcMetric.Training.Application.Features.TrainingCatalogue.Queries;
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

        // Register MeetingPlatform Command Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<CreateMeetingPlatformCommand, ValueDataResponse<MeetingPlatformDto>>, CreateMeetingPlatformCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateMeetingPlatformCommand, ValueDataResponse<MeetingPlatformDto>>, UpdateMeetingPlatformCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<DeleteMeetingPlatformCommand, ValueDataResponse<bool>>, DeleteMeetingPlatformCommandHandler>();

        // Register MeetingPlatform Query Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetAllMeetingPlatformsQuery, PaginatedListResponse<MeetingPlatformDto>>, GetAllMeetingPlatformsQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetMeetingPlatformByIdQuery, ValueDataResponse<MeetingPlatformDto>>, GetMeetingPlatformByIdQueryHandler>();

        // Register Room Command Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<CreateRoomCommand, ValueDataResponse<RoomDto>>, CreateRoomCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateRoomCommand, ValueDataResponse<RoomDto>>, UpdateRoomCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<DeleteRoomCommand, ValueDataResponse<bool>>, DeleteRoomCommandHandler>();

        // Register Room Query Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetAllRoomsQuery, PaginatedListResponse<RoomDto>>, GetAllRoomsQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetRoomByIdQuery, ValueDataResponse<RoomDto>>, GetRoomByIdQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetRoomsByMeetingPlatformQuery, ValueDataResponse<List<RoomDto>>>, GetRoomsByMeetingPlatformQueryHandler>();

        // Register TrainingGroup Command Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<CreateTrainingGroupCommand, ValueDataResponse<TrainingGroupDto>>, CreateTrainingGroupCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateTrainingGroupCommand, ValueDataResponse<TrainingGroupDto>>, UpdateTrainingGroupCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<DeleteTrainingGroupCommand, ValueDataResponse<bool>>, DeleteTrainingGroupCommandHandler>();

        // Register TrainingGroup Query Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetAllTrainingGroupsQuery, PaginatedListResponse<TrainingGroupDto>>, GetAllTrainingGroupsQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetTrainingGroupByIdQuery, ValueDataResponse<TrainingGroupDto>>, GetTrainingGroupByIdQueryHandler>();

        // Register Exam Command Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<CreateExamCommand, ValueDataResponse<ExamDto>>, CreateExamCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateExamCommand, ValueDataResponse<ExamDto>>, UpdateExamCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<DeleteExamCommand, ValueDataResponse<bool>>, DeleteExamCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateExamStatusCommand, ValueDataResponse<ExamDto>>, UpdateExamStatusCommandHandler>();

        // Register Exam Query Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetAllExamsQuery, PaginatedListResponse<ExamDto>>, GetAllExamsQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetExamByIdQuery, ValueDataResponse<ExamDto>>, GetExamByIdQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetExamStatsQuery, ValueDataResponse<ExamStatsDto>>, GetExamStatsQueryHandler>();

        // --- Curriculum registrations ---
        // Commands
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Curriculums.Commands.CreateCurriculumCommand, Guid>, QcMetric.Training.Application.Features.Curriculums.Handlers.CreateCurriculumHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Curriculums.Commands.UpdateCurriculumCommand, bool>, QcMetric.Training.Application.Features.Curriculums.Handlers.UpdateCurriculumCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Curriculums.Commands.DeleteCurriculumCommand, bool>, QcMetric.Training.Application.Features.Curriculums.Handlers.DeleteCurriculumCommandHandler>();

        // Queries
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.Curriculums.Queries.GetAllCurriculumsQuery, List<CurriculumDto>>, QcMetric.Training.Application.Features.Curriculums.Handlers.GetAllCurriculumsHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.Curriculums.Queries.GetCurriculumByIdQuery, CurriculumDto?>, QcMetric.Training.Application.Features.Curriculums.Handlers.GetCurriculumByIdQueryHandler>();

        // --- CurriculumTraining registrations ---
        // Queries
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.CurriculumTraining.Queries.GetAllCurriculumTrainingsQuery, List<QcMetric.Training.Shared.DTOs.SharedMetadata.CurriculumTrainingDto>>, QcMetric.Training.Application.Features.CurriculumTraining.Handlers.GetAllCurriculumTrainingsQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.CurriculumTraining.Queries.GetCurriculumTrainingByIdQuery, QcMetric.Training.Shared.DTOs.SharedMetadata.CurriculumTrainingDto?>, QcMetric.Training.Application.Features.CurriculumTraining.Handlers.GetCurriculumTrainingByIdQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.CurriculumTraining.Queries.GetCurriculumTrainingsByCurriculumIdQuery, List<QcMetric.Training.Shared.DTOs.SharedMetadata.CurriculumTrainingDto>>, QcMetric.Training.Application.Features.CurriculumTraining.Handlers.GetCurriculumTrainingsByCurriculumIdQueryHandler>();

        // Commands
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.CurriculumTraining.Commands.CreateCurriculumTrainingCommand, bool>, QcMetric.Training.Application.Features.CurriculumTraining.Handlers.CreateCurriculumTrainingCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.CurriculumTraining.Commands.UpdateCurriculumTrainingCommand, bool>, QcMetric.Training.Application.Features.CurriculumTraining.Handlers.UpdateCurriculumTrainingCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.CurriculumTraining.Commands.DeleteCurriculumTrainingCommand, bool>, QcMetric.Training.Application.Features.CurriculumTraining.Handlers.DeleteCurriculumTrainingCommandHandler>();
        // Register TrainingCatalogue Command Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<CreateTrainingCatalogueCommand, ValueDataResponse<TrainingCatalogueDto>>, CreateTrainingCatalogueCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateTrainingCatalogueCommand, ValueDataResponse<TrainingCatalogueDto>>, UpdateTrainingCatalogueCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<DeleteTrainingCatalogueCommand, DataResponse>, DeleteTrainingCatalogueCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateTrainingCatalogueStatusCommand, ValueDataResponse<TrainingCatalogueDto>>, UpdateTrainingCatalogueStatusCommandHandler>();

        // Register TrainingCatalogue Query Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetAllTrainingCataloguesQuery, PaginatedListResponse<TrainingCatalogueDto>>, GetAllTrainingCataloguesQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetTrainingCatalogueByIdQuery, ValueDataResponse<TrainingCatalogueDto>>, GetTrainingCatalogueByIdQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetTrainingCatalogueStatsQuery, ValueDataResponse<TrainingCatalogueStatsDto>>, GetTrainingCatalogueStatsQueryHandler>();

        // Register AutoMapper (if needed)
        // services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);

        return services;
    }
}
