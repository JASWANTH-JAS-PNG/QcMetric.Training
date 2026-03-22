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
using QcMetric.Training.Application.Features.TrainingAssignment.Commands;
using QcMetric.Training.Application.Features.TrainingAssignment.Queries;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.Response;
using QcMetric.Platform.Abstractions.Handlers;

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
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetTrainingGroupStatsQuery, ValueDataResponse<TrainingGroupStatsDto>>, GetTrainingGroupStatsQueryHandler>();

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
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Curriculums.Commands.DeleteCurriculumTrainingCommand, bool>, QcMetric.Training.Application.Features.Curriculums.Handlers.DeleteCurriculumTrainingCommandHandler>();

        // Queries
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.Curriculums.Queries.GetAllCurriculumsQuery, List<CurriculumDto>>, QcMetric.Training.Application.Features.Curriculums.Handlers.GetAllCurriculumsHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.Curriculums.Queries.GetCurriculumByIdQuery, CurriculumDto?>, QcMetric.Training.Application.Features.Curriculums.Handlers.GetCurriculumByIdQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.Curriculums.Queries.GetCurriculumsPaginatedQuery, PaginatedListResponse<CurriculumDto>>, QcMetric.Training.Application.Features.Curriculums.Handlers.GetCurriculumsPaginatedQueryHandler>();

        // CurriculumTraining handlers removed - managed via Curriculums commands/handlers
        // Register TrainingCatalogue Command Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<CreateTrainingCatalogueCommand, ValueDataResponse<TrainingCatalogueDto>>, CreateTrainingCatalogueCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateTrainingCatalogueCommand, ValueDataResponse<TrainingCatalogueDto>>, UpdateTrainingCatalogueCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<DeleteTrainingCatalogueCommand, DataResponse>, DeleteTrainingCatalogueCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateTrainingCatalogueStatusCommand, ValueDataResponse<TrainingCatalogueDto>>, UpdateTrainingCatalogueStatusCommandHandler>();

        // Register TrainingCatalogue Query Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetAllTrainingCataloguesQuery, PaginatedListResponse<TrainingCatalogueDto>>, GetAllTrainingCataloguesQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetTrainingCatalogueByIdQuery, ValueDataResponse<TrainingCatalogueDto>>, GetTrainingCatalogueByIdQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetTrainingCatalogueStatsQuery, ValueDataResponse<TrainingCatalogueStatsDto>>, GetTrainingCatalogueStatsQueryHandler>();

        // Register Classroom Command Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<Features.Classroom.Commands.CreateClassroomCommand, Guid>, QcMetric.Training.Application.Features.Classroom.Handlers.CreateClassroomCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Classroom.Commands.UpdateClassroomCommand, bool>, QcMetric.Training.Application.Features.Classroom.Handlers.UpdateClassroomCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Classroom.Commands.SoftDeleteClassroomCommand, bool>, QcMetric.Training.Application.Features.Classroom.Handlers.SoftDeleteClassroomCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Classroom.Commands.ScheduleClassroomCommand, bool>, QcMetric.Training.Application.Features.Classroom.Handlers.ScheduleClassroomCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Classroom.Commands.CancelClassroomCommand, bool>, QcMetric.Training.Application.Features.Classroom.Handlers.CancelClassroomCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Classroom.Commands.UpdateClassroomStatusCommand, bool>, QcMetric.Training.Application.Features.Classroom.Handlers.UpdateClassroomStatusCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Classroom.Commands.MarkAttendanceCommand, List<ClassroomAttendanceDto>>, QcMetric.Training.Application.Features.Classroom.Handlers.MarkAttendanceCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Classroom.Commands.ReassignParticipantCommand, bool>, QcMetric.Training.Application.Features.Classroom.Handlers.ReassignParticipantCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Training.Application.Features.Classroom.Commands.DeleteSessionParticipantCommand, bool>, QcMetric.Training.Application.Features.Classroom.Handlers.DeleteSessionParticipantCommandHandler>();

        // Register Classroom Query Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.Classroom.Queries.GetClassroomByIdQuery, ClassroomDto?>, QcMetric.Training.Application.Features.Classroom.Handlers.GetClassroomByIdQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.Classroom.Queries.GetAllClassroomsQuery, List<ClassroomListDto>>, QcMetric.Training.Application.Features.Classroom.Handlers.GetAllClassroomsQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.Classroom.Queries.GetPaginatedClassroomsQuery, (List<ClassroomListDto> Items, int TotalCount)>, QcMetric.Training.Application.Features.Classroom.Handlers.GetPaginatedClassroomsQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.Classroom.Queries.GetClassroomSummaryQuery, ClassroomSummaryDto>, QcMetric.Training.Application.Features.Classroom.Handlers.GetClassroomSummaryQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Training.Application.Features.Classroom.Queries.GetSessionParticipantsQuery, List<ClassroomParticipantDto>>, QcMetric.Training.Application.Features.Classroom.Handlers.GetSessionParticipantsQueryHandler>();
        // Register TrainingAssignment Command Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<CreateTrainingAssignmentCommand, ValueDataResponse<List<TrainingAssignmentDto>>>, CreateTrainingAssignmentCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<UpdateTrainingAssignmentCommand, ValueDataResponse<TrainingAssignmentDto>>, UpdateTrainingAssignmentCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<DeleteTrainingAssignmentCommand, DataResponse>, DeleteTrainingAssignmentCommandHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.ICommandHandler<ToggleAssignmentActiveCommand, DataResponse>, ToggleAssignmentActiveCommandHandler>();

        // Register TrainingAssignment Query Handlers
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetAllTrainingAssignmentsQuery, PaginatedListResponse<TrainingAssignmentDto>>, GetAllTrainingAssignmentsQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetTrainingAssignmentByIdQuery, ValueDataResponse<TrainingAssignmentDto>>, GetTrainingAssignmentByIdQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetTrainingAssignmentStatsQuery, ValueDataResponse<TrainingAssignmentStatsDto>>, GetTrainingAssignmentStatsQueryHandler>();
        services.AddScoped<QcMetric.Platform.Abstractions.Handlers.IQueryHandler<GetTrainingAssignmentSummariesQuery, ValueDataResponse<List<TrainingAssignmentSummaryDto>>>, GetTrainingAssignmentSummariesQueryHandler>();

        // Register AutoMapper (if needed)
        // services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);

        return services;
    }
}
