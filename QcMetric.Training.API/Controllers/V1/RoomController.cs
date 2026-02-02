using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.Room.Commands;
using QcMetric.Training.Application.Features.Room.Queries;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;
using QcMetric.Platform.Security.Context;

namespace QcMetric.Training.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class RoomController : ControllerBase
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<RoomController> _logger;

    public RoomController(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        ITenantContext tenantContext,
        ILogger<RoomController> logger)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all rooms with pagination and filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedListResponse<RoomDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<RoomDto>>> GetAll(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] Guid? meetingPlatformId = null,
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

            var query = new GetAllRoomsQuery(pagination, searchTerm, meetingPlatformId, isActive)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving rooms");
            return StatusCode(500, PaginatedListResponse<RoomDto>.Failure(
                "An error occurred while retrieving rooms"));
        }
    }

    /// <summary>
    /// Get room by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<RoomDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<RoomDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetRoomByIdQuery(id)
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
            _logger.LogError(ex, "Error retrieving room {Id}", id);
            return StatusCode(500, ValueDataResponse<RoomDto>.Failure(
                "An error occurred while retrieving the room"));
        }
    }

    /// <summary>
    /// Get rooms by meeting platform ID
    /// </summary>
    [HttpGet("by-platform/{meetingPlatformId}")]
    [ProducesResponseType(typeof(ValueDataResponse<List<RoomDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ValueDataResponse<List<RoomDto>>>> GetByMeetingPlatform(
        Guid meetingPlatformId, 
        [FromQuery] bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetRoomsByMeetingPlatformQuery(meetingPlatformId, isActive)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving rooms for meeting platform {MeetingPlatformId}", meetingPlatformId);
            return StatusCode(500, ValueDataResponse<List<RoomDto>>.Failure(
                "An error occurred while retrieving rooms"));
        }
    }

    /// <summary>
    /// Create a new room
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ValueDataResponse<RoomDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<RoomDto>>> Create(
        [FromBody] CreateRoomRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new CreateRoomCommand(request)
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
            _logger.LogError(ex, "Error creating room");
            return StatusCode(500, ValueDataResponse<RoomDto>.Failure(
                "An error occurred while creating the room"));
        }
    }

    /// <summary>
    /// Update an existing room
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<RoomDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<RoomDto>>> Update(
        Guid id,
        [FromBody] UpdateRoomRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (id != request.Id)
            {
                return BadRequest(ValueDataResponse<RoomDto>.Failure(
                    "ID mismatch between route and request body"));
            }

            var command = new UpdateRoomCommand(id, request)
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
            _logger.LogError(ex, "Error updating room {Id}", id);
            return StatusCode(500, ValueDataResponse<RoomDto>.Failure(
                "An error occurred while updating the room"));
        }
    }

    /// <summary>
    /// Delete a room (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(DataResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DataResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new DeleteRoomCommand(id)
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
            _logger.LogError(ex, "Error deleting room {Id}", id);
            return StatusCode(500, new DataResponse
            {
                IsSuccess = false,
                EndUserMessage = "An error occurred while deleting the room"
            });
        }
    }
}
