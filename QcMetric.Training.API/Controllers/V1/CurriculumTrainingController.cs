using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.CurriculumTraining.Commands;
using QcMetric.Training.Application.Features.CurriculumTraining.Queries;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs.SharedMetadata;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.API.Controllers.V1;

/// <summary>
/// Curriculum Training API Controller - Manages curriculum-training relationships
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class CurriculumTrainingController : ControllerBase
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<CurriculumTrainingController> _logger;

    public CurriculumTrainingController(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        ITenantContext tenantContext,
        ILogger<CurriculumTrainingController> logger)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all curriculum trainings
    /// </summary>
    [HttpGet]
    [Authorize(Policy = AppAuthPolicies.CategoryView)]
    [ProducesResponseType(typeof(ListDataResponse<CurriculumTrainingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ListDataResponse<CurriculumTrainingDto>>> GetAll(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting all curriculum trainings for tenant {TenantId}", _tenantContext.TenantId);
        
        var query = new GetAllCurriculumTrainingsQuery();
        var items = await _queryDispatcher.DispatchAsync(query, cancellationToken);
        
        return Ok(ListDataResponse<CurriculumTrainingDto>.Success(items, "Curriculum trainings retrieved successfully"));
    }

    /// <summary>
    /// Get curriculum training by composite key
    /// </summary>
    [HttpGet("{curriculumId:guid}/{trainingId:guid}")]
    [Authorize(Policy = AppAuthPolicies.CategoryView)]
    [ProducesResponseType(typeof(ValueDataResponse<CurriculumTrainingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<CurriculumTrainingDto>>> GetById(
        Guid curriculumId, 
        Guid trainingId, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting curriculum training: CurriculumId {CurriculumId}, TrainingId {TrainingId}", 
            curriculumId, trainingId);
        
        var query = new GetCurriculumTrainingByIdQuery(curriculumId, trainingId);
        var item = await _queryDispatcher.DispatchAsync(query, cancellationToken);
        
        if (item == null)
        {
            return NotFound(ValueDataResponse<CurriculumTrainingDto>.Failure("Curriculum training not found"));
        }
        
        return Ok(ValueDataResponse<CurriculumTrainingDto>.Success(item, "Curriculum training retrieved successfully"));
    }

    /// <summary>
    /// Get all trainings for a specific curriculum
    /// </summary>
    [HttpGet("curriculum/{curriculumId:guid}")]
    [Authorize(Policy = AppAuthPolicies.CategoryView)]
    [ProducesResponseType(typeof(ListDataResponse<CurriculumTrainingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ListDataResponse<CurriculumTrainingDto>>> GetByCurriculumId(
        Guid curriculumId, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting trainings for curriculum {CurriculumId}", curriculumId);
        
        var query = new GetCurriculumTrainingsByCurriculumIdQuery(curriculumId);
        var items = await _queryDispatcher.DispatchAsync(query, cancellationToken);
        
        return Ok(ListDataResponse<CurriculumTrainingDto>.Success(items, "Curriculum trainings retrieved successfully"));
    }

    /// <summary>
    /// Create a new curriculum training relationship
    /// </summary>
    [HttpPost]
    [Authorize(Policy = AppAuthPolicies.CategoryCreate)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Create(
        [FromBody] CurriculumTrainingDto request, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating curriculum training: CurriculumId {CurriculumId}, TrainingId {TrainingId}, Type {TrainingType}", 
            request.CurriculumId, request.TrainingId, request.TrainingType);
        
        var command = new CreateCurriculumTrainingCommand(request);
        var success = await _commandDispatcher.DispatchAsync(command, cancellationToken);
        
        return CreatedAtAction(
            nameof(GetById),
            new { curriculumId = request.CurriculumId, trainingId = request.TrainingId },
            ValueDataResponse<bool>.Success(success, "Curriculum training created successfully"));
    }

    /// <summary>
    /// Update an existing curriculum training relationship
    /// </summary>
    [HttpPut("{curriculumId:guid}/{trainingId:guid}")]
    [Authorize(Policy = AppAuthPolicies.CategoryUpdate)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Update(
        Guid curriculumId,
        Guid trainingId,
        [FromBody] CurriculumTrainingDto request, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating curriculum training: CurriculumId {CurriculumId}, TrainingId {TrainingId}", 
            curriculumId, trainingId);
        
        if (curriculumId != request.CurriculumId || trainingId != request.TrainingId)
        {
            return BadRequest(ValueDataResponse<bool>.Failure("Curriculum training ID mismatch"));
        }
        
        var command = new UpdateCurriculumTrainingCommand(request);
        var success = await _commandDispatcher.DispatchAsync(command, cancellationToken);
        
        if (!success)
        {
            return NotFound(ValueDataResponse<bool>.Failure("Curriculum training not found"));
        }
        
        return Ok(ValueDataResponse<bool>.Success(true, "Curriculum training updated successfully"));
    }

    /// <summary>
    /// Delete a curriculum training relationship
    /// </summary>
    [HttpDelete("{curriculumId:guid}/{trainingId:guid}")]
    [Authorize(Policy = AppAuthPolicies.CategoryDelete)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Delete(
        Guid curriculumId,
        Guid trainingId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting curriculum training: CurriculumId {CurriculumId}, TrainingId {TrainingId}", 
            curriculumId, trainingId);
        
        var command = new DeleteCurriculumTrainingCommand(curriculumId, trainingId);
        var success = await _commandDispatcher.DispatchAsync(command, cancellationToken);
        
        if (!success)
        {
            return NotFound(ValueDataResponse<bool>.Failure("Curriculum training not found"));
        }
        
        return Ok(ValueDataResponse<bool>.Success(true, "Curriculum training deleted successfully"));
    }
}
