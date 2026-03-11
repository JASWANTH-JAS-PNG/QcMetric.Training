using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.Curriculums.Commands;
using QcMetric.Training.Application.Features.Curriculums.Queries;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.API.Controllers.V1;

/// <summary>
/// Curriculums API Controller
/// Manages Curriculum CRUD including the child CurriculumTraining rows (sequence, waiting period, type).
/// Training rows are saved atomically with the curriculum — no separate CurriculumTraining endpoints.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class CurriculumsController : ControllerBase
{
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly ILogger<CurriculumsController> _logger;

    public CurriculumsController(
        IQueryDispatcher queryDispatcher,
        ICommandDispatcher commandDispatcher,
        ILogger<CurriculumsController> logger)
    {
        _queryDispatcher = queryDispatcher;
        _commandDispatcher = commandDispatcher;
        _logger = logger;
    }

    /// <summary>
    /// Get all curriculums (with their training lists).
    /// </summary>
    [HttpGet]
    //[Authorize(Policy = AppAuthPolicies.CurriculumView)]
    [ProducesResponseType(typeof(ListDataResponse<CurriculumDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ListDataResponse<CurriculumDto>>> GetAll(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting all curriculums");
        var result = await _queryDispatcher.DispatchAsync(new GetAllCurriculumsQuery(), cancellationToken);
        return Ok(ListDataResponse<CurriculumDto>.Success(result, "Curriculums retrieved successfully"));
    }

    /// <summary>
    /// Get paginated curriculums with optional search.
    /// </summary>
    /// <param name="pageIndex">Page number (1-based, default 1)</param>
    /// <param name="pageSize">Items per page (max 100, default 20)</param>
    /// <param name="searchTerm">Optional search term (matches Name, Code, Description)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpGet("paginated")]
    //[Authorize(Policy = AppAuthPolicies.CurriculumView)]
    [ProducesResponseType(typeof(PaginatedListResponse<CurriculumDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<CurriculumDto>>> GetPaginated(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Getting paginated curriculums: Page {PageIndex}, Size {PageSize}, Search: {SearchTerm}",
            pageIndex, pageSize, searchTerm);

        var query = new GetCurriculumsPaginatedQuery
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SearchTerm = searchTerm
        };

        var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a single curriculum by ID (includes its ordered training list).
    /// </summary>
    [HttpGet("{id:guid}")]
    //[Authorize(Policy = AppAuthPolicies.CurriculumView)]
    [ProducesResponseType(typeof(ValueDataResponse<CurriculumDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<CurriculumDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting curriculum {Id}", id);
        var result = await _queryDispatcher.DispatchAsync(new GetCurriculumByIdQuery { Id = id }, cancellationToken);
        if (result == null)
            return NotFound(ValueDataResponse<CurriculumDto>.Failure("Curriculum not found"));
        return Ok(ValueDataResponse<CurriculumDto>.Success(result, "Curriculum retrieved successfully"));
    }

    /// <summary>
    /// Create a new curriculum together with its training list.
    /// The request body must include at least one training entry.
    /// </summary>
    [HttpPost]
    //[Authorize(Policy = AppAuthPolicies.CurriculumCreate)]
    [ProducesResponseType(typeof(ValueDataResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<Guid>>> Create(
        [FromBody] CreateCurriculumRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating curriculum '{Name}'", request.Name);

        var command = new CreateCurriculumCommand
        {
            Name = request.Name,
            Description = request.Description,
            CurriculumCode = request.CurriculumCode,
            VersionNumber = request.VersionNumber,
            Status = request.Status,
            Trainings = request.Trainings
        };

        var curriculumId = await _commandDispatcher.DispatchAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = curriculumId },
            ValueDataResponse<Guid>.Success(curriculumId, "Curriculum created successfully"));
    }

    /// <summary>
    /// Update an existing curriculum and replace its training list.
    /// Providing an empty Trainings list clears all trainings.
    /// </summary>
    [HttpPut("{id:guid}")]
    //[Authorize(Policy = AppAuthPolicies.CurriculumUpdate)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Update(
        Guid id,
        [FromBody] UpdateCurriculumRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating curriculum {Id}", id);

        var command = new UpdateCurriculumCommand
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            CurriculumCode = request.CurriculumCode,
            VersionNumber = request.VersionNumber,
            Status = request.Status,
            Trainings = request.Trainings
        };

        var success = await _commandDispatcher.DispatchAsync(command, cancellationToken);
        if (!success)
            return NotFound(ValueDataResponse<bool>.Failure("Curriculum not found"));
        return Ok(ValueDataResponse<bool>.Success(true, "Curriculum updated successfully"));
    }

    /// <summary>
    /// Delete a curriculum and all its associated training rows.
    /// </summary>
    [HttpDelete("{id:guid}")]
    //[Authorize(Policy = AppAuthPolicies.CurriculumDelete)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting curriculum {Id}", id);
        var success = await _commandDispatcher.DispatchAsync(new DeleteCurriculumCommand { Id = id }, cancellationToken);
        if (!success)
            return NotFound(ValueDataResponse<bool>.Failure("Curriculum not found"));
        return Ok(ValueDataResponse<bool>.Success(true, "Curriculum deleted successfully"));
    }

    /// <summary>
    /// Delete a single training entry (CurriculumTraining) from a curriculum.
    /// The parent curriculum is NOT affected — only the child row is soft-deleted.
    /// </summary>
    [HttpDelete("{curriculumId:guid}/trainings/{curriculumTrainingId:guid}")]
    //[Authorize(Policy = AppAuthPolicies.CurriculumUpdate)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> DeleteTraining(
        Guid curriculumId,
        Guid curriculumTrainingId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Deleting CurriculumTraining {CurriculumTrainingId} from Curriculum {CurriculumId}",
            curriculumTrainingId, curriculumId);

        var command = new DeleteCurriculumTrainingCommand
        {
            CurriculumId = curriculumId,
            CurriculumTrainingId = curriculumTrainingId
        };

        var success = await _commandDispatcher.DispatchAsync(command, cancellationToken);
        if (!success)
            return NotFound(ValueDataResponse<bool>.Failure("Curriculum training entry not found"));
        return Ok(ValueDataResponse<bool>.Success(true, "Curriculum training entry deleted successfully"));
    }
}
