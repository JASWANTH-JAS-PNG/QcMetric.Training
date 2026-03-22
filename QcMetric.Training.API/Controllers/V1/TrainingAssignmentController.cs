using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.TrainingAssignment.Commands;
using QcMetric.Training.Application.Features.TrainingAssignment.Queries;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;
using QcMetric.Platform.Security.Context;

namespace QcMetric.Training.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class TrainingAssignmentController : ControllerBase
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<TrainingAssignmentController> _logger;

    public TrainingAssignmentController(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        ITenantContext tenantContext,
        ILogger<TrainingAssignmentController> logger)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all assignments with pagination and filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedListResponse<TrainingAssignmentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<TrainingAssignmentDto>>> GetAll(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? assignmentLevel = null,
        [FromQuery] string? trainingType = null,
        [FromQuery] string? priority = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] Guid? typeId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var pagination = new PaginationParameters
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var query = new GetAllTrainingAssignmentsQuery(
                pagination, searchTerm, assignmentLevel, trainingType,
                priority, isActive, typeId)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving training assignments");
            return StatusCode(500, PaginatedListResponse<TrainingAssignmentDto>.Failure(
                "An error occurred while retrieving training assignments"));
        }
    }

    /// <summary>
    /// Get assignment by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingAssignmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<TrainingAssignmentDto>>> GetById(
        Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetTrainingAssignmentByIdQuery(id)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving assignment {Id}", id);
            return StatusCode(500, ValueDataResponse<TrainingAssignmentDto>.Failure(
                "An error occurred while retrieving the assignment"));
        }
    }

    /// <summary>
    /// Get assignment statistics (dashboard)
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingAssignmentStatsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ValueDataResponse<TrainingAssignmentStatsDto>>> GetStats(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetTrainingAssignmentStatsQuery()
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving assignment statistics");
            return StatusCode(500, ValueDataResponse<TrainingAssignmentStatsDto>.Failure(
                "An error occurred while retrieving assignment statistics"));
        }
    }

    /// <summary>
    /// Get assignment summaries grouped by training
    /// </summary>
    [HttpGet("summaries")]
    [ProducesResponseType(typeof(ValueDataResponse<List<TrainingAssignmentSummaryDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ValueDataResponse<List<TrainingAssignmentSummaryDto>>>> GetSummaries(
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? trainingType = null,
        [FromQuery] string? assignmentLevel = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetTrainingAssignmentSummariesQuery(searchTerm, trainingType, assignmentLevel)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving assignment summaries");
            return StatusCode(500, ValueDataResponse<List<TrainingAssignmentSummaryDto>>.Failure(
                "An error occurred while retrieving assignment summaries"));
        }
    }

    /// <summary>
    /// Create a training assignment
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ValueDataResponse<List<TrainingAssignmentDto>>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<List<TrainingAssignmentDto>>>> Create(
        [FromBody] CreateTrainingAssignmentRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ValueDataResponse<List<TrainingAssignmentDto>>.Failure("Invalid request"));

            var command = new CreateTrainingAssignmentCommand(request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetAll), result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating training assignment");
            return StatusCode(500, ValueDataResponse<List<TrainingAssignmentDto>>.Failure(
                "An error occurred while creating training assignment"));
        }
    }

    /// <summary>
    /// Batch create assignments: one training assigned to multiple targets
    /// </summary>
    [HttpPost("batch")]
    [ProducesResponseType(typeof(ValueDataResponse<List<TrainingAssignmentDto>>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<List<TrainingAssignmentDto>>>> BatchCreate(
        [FromBody] BatchCreateTrainingAssignmentRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ValueDataResponse<List<TrainingAssignmentDto>>.Failure("Invalid request"));

            var allDtos = new List<TrainingAssignmentDto>();
            var errors = new List<string>();

            foreach (var target in request.Targets)
            {
                var singleRequest = new CreateTrainingAssignmentRequest
                {
                    AssignmentLevel = target.AssignmentLevel,
                    TrainingType = request.TrainingType,
                    TypeId = request.TypeId,
                    AssignedToUserId = target.AssignedToUserId,
                    AssignedToGroupId = target.AssignedToGroupId,
                    AssignedToDepartmentId = target.AssignedToDepartmentId,
                    AssignedToRoleId = target.AssignedToRoleId,
                    AssignedToPlantId = target.AssignedToPlantId,
                    AssignedToOrganizationId = target.AssignedToOrganizationId,
                    ValidityDays = request.ValidityDays,
                    ValidityFromDate = request.ValidityFromDate,
                    DueDate = request.DueDate,
                    Priority = request.Priority,
                    Remarks = request.Remarks
                };

                var command = new CreateTrainingAssignmentCommand(singleRequest)
                {
                    CorrelationId = HttpContext.TraceIdentifier,
                    TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
                };

                var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);
                if (result.IsSuccess)
                {
                    if (result.Result != null && result.Result.Count > 0)
                        allDtos.AddRange(result.Result);
                    // else: duplicate skipped silently (empty list = already existed)
                }
                else
                    errors.Add(result.EndUserMessage ?? "Unknown error");
            }

            // If nothing was created and there are no errors, all were duplicates
            if (allDtos.Count == 0 && errors.Count == 0)
                return CreatedAtAction(nameof(GetAll),
                    ValueDataResponse<List<TrainingAssignmentDto>>.Success(allDtos,
                        $"All {request.Targets.Count} assignment(s) already exist — no duplicates created."));

            if (allDtos.Count == 0 && errors.Count > 0)
                return BadRequest(ValueDataResponse<List<TrainingAssignmentDto>>.Failure(
                    string.Join("; ", errors)));

            var skipped = request.Targets.Count - allDtos.Count - errors.Count;
            var message = $"{allDtos.Count} assignment(s) created successfully";
            if (skipped > 0)
                message += $" ({skipped} already existed)";
            if (errors.Count > 0)
                message += $" ({errors.Count} failed)";

            return CreatedAtAction(nameof(GetAll),
                ValueDataResponse<List<TrainingAssignmentDto>>.Success(allDtos, message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error batch-creating training assignments");
            return StatusCode(500, ValueDataResponse<List<TrainingAssignmentDto>>.Failure(
                "An error occurred while batch-creating training assignments"));
        }
    }

    /// <summary>
    /// Update an assignment (fields, validity, priority, remarks)
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingAssignmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<TrainingAssignmentDto>>> Update(
        Guid id,
        [FromBody] UpdateTrainingAssignmentRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new UpdateTrainingAssignmentCommand(id, request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
                return result.EndUserMessage == "Assignment not found" ? NotFound(result) : BadRequest(result);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating assignment {Id}", id);
            return StatusCode(500, ValueDataResponse<TrainingAssignmentDto>.Failure(
                "An error occurred while updating the assignment"));
        }
    }

    /// <summary>
    /// Delete an assignment (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(DataResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DataResponse>> Delete(
        Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new DeleteTrainingAssignmentCommand(id)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting assignment {Id}", id);
            return StatusCode(500, new DataResponse
            {
                IsSuccess = false,
                EndUserMessage = "An error occurred while deleting the assignment"
            });
        }
    }

    /// <summary>
    /// Activate or deactivate an assignment
    /// </summary>
    [HttpPost("{id}/toggle-active")]
    [ProducesResponseType(typeof(DataResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DataResponse>> ToggleActive(
        Guid id,
        [FromBody] ToggleAssignmentActiveRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(new DataResponse { IsSuccess = false, EndUserMessage = "Invalid request" });

            var command = new ToggleAssignmentActiveCommand(id, request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling assignment active state {Id}", id);
            return StatusCode(500, new DataResponse
            {
                IsSuccess = false,
                EndUserMessage = "An error occurred while toggling assignment active state"
            });
        }
    }
}
