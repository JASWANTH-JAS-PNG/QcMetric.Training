using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.Exam.Commands;
using QcMetric.Training.Application.Features.Exam.Queries;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;
using QcMetric.Platform.Security.Context;

namespace QcMetric.Training.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ExamController : ControllerBase
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<ExamController> _logger;

    public ExamController(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        ITenantContext tenantContext,
        ILogger<ExamController> logger)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all exams with pagination and filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedListResponse<ExamDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<ExamDto>>> GetAll(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? status = null,
        [FromQuery] string? statuses = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] string? categoryNames = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? functionality = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var pagination = new PaginationParameters
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var query = new GetAllExamsQuery(pagination, searchTerm, status, categoryId, isActive, functionality, statuses, categoryNames)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving exams");
            return StatusCode(500, PaginatedListResponse<ExamDto>.Failure(
                "An error occurred while retrieving exams"));
        }
    }

    /// <summary>
    /// Get exam by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<ExamDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<ExamDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetExamByIdQuery(id)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving exam {ExamId}", id);
            return StatusCode(500, ValueDataResponse<ExamDto>.Failure(
                "An error occurred while retrieving the exam"));
        }
    }

    /// <summary>
    /// Get exam statistics
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ValueDataResponse<ExamStatsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ValueDataResponse<ExamStatsDto>>> GetStats(CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetExamStatsQuery()
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving exam statistics");
            return StatusCode(500, ValueDataResponse<ExamStatsDto>.Failure(
                "An error occurred while retrieving exam statistics"));
        }
    }

    /// <summary>
    /// Create a new exam
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ValueDataResponse<ExamDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<ExamDto>>> Create(
        [FromBody] CreateExamRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ValueDataResponse<ExamDto>.Failure("Invalid request"));
            }

            var command = new CreateExamCommand(request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Result?.Id }, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating exam");
            return StatusCode(500, ValueDataResponse<ExamDto>.Failure(
                "An error occurred while creating the exam"));
        }
    }

    /// <summary>
    /// Update an existing exam
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<ExamDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<ExamDto>>> Update(
        Guid id,
        [FromBody] UpdateExamRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ValueDataResponse<ExamDto>.Failure("Invalid request"));
            }

            var command = new UpdateExamCommand(id, request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
            {
                if (result.EndUserMessage.Contains("not found", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(result);
                }
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating exam {ExamId}", id);
            return StatusCode(500, ValueDataResponse<ExamDto>.Failure(
                "An error occurred while updating the exam"));
        }
    }

    /// <summary>
    /// Update exam status (Draft, Submitted, Active, Inactive)
    /// </summary>
    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(ValueDataResponse<ExamDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<ExamDto>>> UpdateStatus(
        Guid id,
        [FromBody] UpdateExamStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ValueDataResponse<ExamDto>.Failure("Invalid request"));
            }

            var command = new UpdateExamStatusCommand(id, request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
            {
                if (result.EndUserMessage.Contains("not found", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(result);
                }
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating exam status {ExamId}", id);
            return StatusCode(500, ValueDataResponse<ExamDto>.Failure(
                "An error occurred while updating the exam status"));
        }
    }

    /// <summary>
    /// Delete an exam
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new DeleteExamCommand(id)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
            {
                if (result.EndUserMessage.Contains("not found", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(result);
                }
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting exam {ExamId}", id);
            return StatusCode(500, ValueDataResponse<bool>.Failure(
                "An error occurred while deleting the exam"));
        }
    }

    /// <summary>
    /// Submit exam for review
    /// </summary>
    [HttpPost("{id}/submit")]
    [ProducesResponseType(typeof(ValueDataResponse<ExamDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<ExamDto>>> Submit(Guid id, CancellationToken cancellationToken = default)
    {
        var request = new UpdateExamStatusRequest { Status = "Submitted" };
        return await UpdateStatus(id, request, cancellationToken);
    }

    /// <summary>
    /// Activate an exam
    /// </summary>
    [HttpPost("{id}/activate")]
    [ProducesResponseType(typeof(ValueDataResponse<ExamDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<ExamDto>>> Activate(Guid id, CancellationToken cancellationToken = default)
    {
        var request = new UpdateExamStatusRequest { Status = "Active" };
        return await UpdateStatus(id, request, cancellationToken);
    }

    /// <summary>
    /// Deactivate an exam
    /// </summary>
    [HttpPost("{id}/deactivate")]
    [ProducesResponseType(typeof(ValueDataResponse<ExamDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<ExamDto>>> Deactivate(Guid id, CancellationToken cancellationToken = default)
    {
        var request = new UpdateExamStatusRequest { Status = "Inactive" };
        return await UpdateStatus(id, request, cancellationToken);
    }

    /// <summary>
    /// Archive an exam - Exam cannot be edited or assigned after archiving
    /// </summary>
    [HttpPost("{id}/archive")]
    [ProducesResponseType(typeof(ValueDataResponse<ExamDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<ExamDto>>> Archive(
        Guid id, 
        [FromBody] ArchiveExamRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new ArchiveExamCommand(id, request ?? new ArchiveExamRequest())
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
            {
                if (result.EndUserMessage.Contains("not found", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(result);
                }
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error archiving exam {ExamId}", id);
            return StatusCode(500, ValueDataResponse<ExamDto>.Failure(
                "An error occurred while archiving the exam"));
        }
    }

    /// <summary>
    /// Get archived exams (for archival list)
    /// </summary>
    [HttpGet("archived")]
    [ProducesResponseType(typeof(PaginatedListResponse<ExamDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<ExamDto>>> GetArchived(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] Guid? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var pagination = new PaginationParameters
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            // Use status=Inactive and isActive=false for archived exams
            var query = new GetAllExamsQuery(pagination, searchTerm, "Inactive", categoryId, false)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving archived exams");
            return StatusCode(500, PaginatedListResponse<ExamDto>.Failure(
                "An error occurred while retrieving archived exams"));
        }
    }

    /// <summary>
    /// Get active exams only (for assignment selection - excludes Draft exams)
    /// </summary>
    [HttpGet("active")]
    [ProducesResponseType(typeof(PaginatedListResponse<ExamDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<ExamDto>>> GetActive(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] Guid? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var pagination = new PaginationParameters
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            // Only return Active exams that can be assigned
            var query = new GetAllExamsQuery(pagination, searchTerm, "Active", categoryId, true)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active exams");
            return StatusCode(500, PaginatedListResponse<ExamDto>.Failure(
                "An error occurred while retrieving active exams"));
        }
    }
}
