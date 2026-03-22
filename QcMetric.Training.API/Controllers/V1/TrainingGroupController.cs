using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.TrainingGroup.Commands;
using QcMetric.Training.Application.Features.TrainingGroup.Queries;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;
using QcMetric.Platform.Security.Context;

namespace QcMetric.Training.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class TrainingGroupController : ControllerBase
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<TrainingGroupController> _logger;

    public TrainingGroupController(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        ITenantContext tenantContext,
        ILogger<TrainingGroupController> logger)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all training groups with pagination and filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedListResponse<TrainingGroupDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<TrainingGroupDto>>> GetAll(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? groupType = null,
        [FromQuery] string? status = null,
        [FromQuery] bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var pagination = new PaginationParameters
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var query = new GetAllTrainingGroupsQuery(pagination, searchTerm, groupType, status, isActive)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving training groups");
            return StatusCode(500, PaginatedListResponse<TrainingGroupDto>.Failure(
                "An error occurred while retrieving training groups"));
        }
    }

    /// <summary>
    /// Get training group by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingGroupDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<TrainingGroupDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetTrainingGroupByIdQuery(id)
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
            _logger.LogError(ex, "Error retrieving training group: {Id}", id);
            return StatusCode(500, ValueDataResponse<TrainingGroupDto>.Failure(
                "An error occurred while retrieving the training group"));
        }
    }

    /// <summary>
    /// Create a new training group
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingGroupDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<TrainingGroupDto>>> Create(
        [FromBody] CreateTrainingGroupRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new CreateTrainingGroupCommand(request)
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
            _logger.LogError(ex, "Error creating training group");
            return StatusCode(500, ValueDataResponse<TrainingGroupDto>.Failure(
                "An error occurred while creating the training group"));
        }
    }

    /// <summary>
    /// Update an existing training group
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingGroupDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<TrainingGroupDto>>> Update(
        Guid id,
        [FromBody] UpdateTrainingGroupRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (id != request.Id)
            {
                return BadRequest(ValueDataResponse<TrainingGroupDto>.Failure("ID mismatch"));
            }

            var command = new UpdateTrainingGroupCommand(request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
            {
                return result.EndUserMessage?.Contains("not found") == true ? NotFound(result) : BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating training group: {Id}", id);
            return StatusCode(500, ValueDataResponse<TrainingGroupDto>.Failure(
                "An error occurred while updating the training group"));
        }
    }

    /// <summary>
    /// Delete a training group (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new DeleteTrainingGroupCommand(id)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting training group: {Id}", id);
            return StatusCode(500, ValueDataResponse<bool>.Failure(
                "An error occurred while deleting the training group"));
        }
    }

    /// <summary>
    /// Get training group statistics
    /// </summary>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(ValueDataResponse<TrainingGroupStatsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ValueDataResponse<TrainingGroupStatsDto>>> GetStatistics(CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetTrainingGroupStatsQuery()
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };
            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving training group statistics");
            return StatusCode(500, ValueDataResponse<TrainingGroupStatsDto>.Failure(
                "An error occurred while retrieving statistics"));
        }
    }
}
