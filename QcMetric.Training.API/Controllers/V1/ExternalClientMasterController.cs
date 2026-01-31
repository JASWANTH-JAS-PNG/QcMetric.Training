using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.ExternalClientMaster.Commands;
using QcMetric.Training.Application.Features.ExternalClientMaster.Queries;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;
using QcMetric.Platform.Security.Context;

namespace QcMetric.Training.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ExternalClientMasterController : ControllerBase
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<ExternalClientMasterController> _logger;

    public ExternalClientMasterController(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        ITenantContext tenantContext,
        ILogger<ExternalClientMasterController> logger)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all external client masters with pagination and filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedListResponse<ExternalClientMasterDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<ExternalClientMasterDto>>> GetAll(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var pagination = new PaginationParameters
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var query = new GetAllExternalClientMastersQuery(pagination, searchTerm, status)
            {
                CorrelationId = HttpContext.TraceIdentifier,
                TenantId = Guid.TryParse(_tenantContext.TenantId, out var tid) ? tid : null
            };

            var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving external client masters");
            return StatusCode(500, PaginatedListResponse<ExternalClientMasterDto>.Failure(
                "An error occurred while retrieving external client masters"));
        }
    }

    /// <summary>
    /// Get external client master by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<ExternalClientMasterDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<ExternalClientMasterDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new GetExternalClientMasterByIdQuery(id)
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
            _logger.LogError(ex, "Error retrieving external client master {Id}", id);
            return StatusCode(500, ValueDataResponse<ExternalClientMasterDto>.Failure(
                "An error occurred while retrieving the external client master"));
        }
    }

    /// <summary>
    /// Create a new external client master
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ValueDataResponse<ExternalClientMasterDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<ExternalClientMasterDto>>> Create(
        [FromBody] CreateExternalClientMasterRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new CreateExternalClientMasterCommand(request)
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
            _logger.LogError(ex, "Error creating external client master");
            return StatusCode(500, ValueDataResponse<ExternalClientMasterDto>.Failure(
                "An error occurred while creating the external client master"));
        }
    }

    /// <summary>
    /// Update an existing external client master
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<ExternalClientMasterDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<ExternalClientMasterDto>>> Update(
        Guid id,
        [FromBody] UpdateExternalClientMasterRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (id != request.Id)
            {
                return BadRequest(ValueDataResponse<ExternalClientMasterDto>.Failure(
                    "ID mismatch between route and request body"));
            }

            var command = new UpdateExternalClientMasterCommand(id, request)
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
            _logger.LogError(ex, "Error updating external client master {Id}", id);
            return StatusCode(500, ValueDataResponse<ExternalClientMasterDto>.Failure(
                "An error occurred while updating the external client master"));
        }
    }

    /// <summary>
    /// Delete an external client master (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(DataResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DataResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new DeleteExternalClientMasterCommand(id)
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
            _logger.LogError(ex, "Error deleting external client master {Id}", id);
            return StatusCode(500, new DataResponse
            {
                IsSuccess = false,
                EndUserMessage = "An error occurred while deleting the external client master"
            });
        }
    }
}
