using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.MeetingPlatform.Commands;
using QcMetric.Training.Application.Features.MeetingPlatform.Queries;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;
using QcMetric.Platform.Security.Context;

namespace QcMetric.Training.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class MeetingPlatformController : ControllerBase
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<MeetingPlatformController> _logger;

    public MeetingPlatformController(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        ITenantContext tenantContext,
        ILogger<MeetingPlatformController> logger)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all meeting platforms with pagination and filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedListResponse<MeetingPlatformDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<MeetingPlatformDto>>> GetAll(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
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

            var query = new GetAllMeetingPlatformsQuery(pagination, searchTerm, isActive)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving meeting platforms");
            return StatusCode(500, PaginatedListResponse<MeetingPlatformDto>.Failure(
                "An error occurred while retrieving meeting platforms"));
        }
    }

    /// <summary>
    /// Get meeting platform by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<MeetingPlatformDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<MeetingPlatformDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetMeetingPlatformByIdQuery(id)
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
            _logger.LogError(ex, "Error retrieving meeting platform {Id}", id);
            return StatusCode(500, ValueDataResponse<MeetingPlatformDto>.Failure(
                "An error occurred while retrieving the meeting platform"));
        }
    }

    /// <summary>
    /// Create a new meeting platform
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ValueDataResponse<MeetingPlatformDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<MeetingPlatformDto>>> Create(
        [FromBody] CreateMeetingPlatformRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new CreateMeetingPlatformCommand(request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Result?.Id },
                result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating meeting platform");
            return StatusCode(500, ValueDataResponse<MeetingPlatformDto>.Failure(
                "An error occurred while creating the meeting platform"));
        }
    }

    /// <summary>
    /// Update an existing meeting platform
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<MeetingPlatformDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<MeetingPlatformDto>>> Update(
        Guid id,
        [FromBody] UpdateMeetingPlatformRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (id != request.Id)
            {
                return BadRequest(ValueDataResponse<MeetingPlatformDto>.Failure(
                    "ID mismatch between route and request body"));
            }

            var command = new UpdateMeetingPlatformCommand(id, request)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result.IsSuccess)
            {
                if (result.EndUserMessage?.Contains("not found") == true)
                {
                    return NotFound(result);
                }
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating meeting platform {Id}", id);
            return StatusCode(500, ValueDataResponse<MeetingPlatformDto>.Failure(
                "An error occurred while updating the meeting platform"));
        }
    }

    /// <summary>
    /// Delete a meeting platform (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(DataResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DataResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new DeleteMeetingPlatformCommand(id)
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
            _logger.LogError(ex, "Error deleting meeting platform {Id}", id);
            return StatusCode(500, new DataResponse
            {
                IsSuccess = false,
                EndUserMessage = "An error occurred while deleting the meeting platform"
            });
        }
    }
}
