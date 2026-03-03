using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.Exam.Queries;

public record GetAllExamsQuery(
    PaginationParameters Pagination,
    string? SearchTerm = null,
    string? Status = null,
    Guid? CategoryId = null,
    bool? IsActive = null,
    string? Functionality = null,
    string? Statuses = null,
    string? CategoryNames = null) : IQuery<PaginatedListResponse<ExamDto>>
{
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
