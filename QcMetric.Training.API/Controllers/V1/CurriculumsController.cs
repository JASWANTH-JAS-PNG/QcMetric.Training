using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.Curriculums.Commands;
using QcMetric.Training.Application.Features.Curriculums.Queries;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;
using QcMetric.Platform.Security.Context;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class CurriculumsController : ControllerBase
{
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ICommandDispatcher _commandDispatcher;

    public CurriculumsController(
        IQueryDispatcher queryDispatcher,
        ICommandDispatcher commandDispatcher)
    {
        _queryDispatcher = queryDispatcher;
        _commandDispatcher = commandDispatcher;
    }

    [HttpGet]
    public async Task<ActionResult<ListDataResponse<CurriculumDto>>> GetAll(CancellationToken cancellationToken)
    {
        var query = new GetAllCurriculumsQuery();
        var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
        return Ok(ListDataResponse<CurriculumDto>.Success(result, "Curriculums retrieved successfully"));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ValueDataResponse<CurriculumDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetCurriculumByIdQuery { Id = id };
        var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
        if (result == null)
            return NotFound(ValueDataResponse<CurriculumDto>.Failure("Curriculum not found"));
        return Ok(ValueDataResponse<CurriculumDto>.Success(result, "Curriculum retrieved successfully"));
    }

    [HttpPost]
    public async Task<ActionResult<ValueDataResponse<Guid>>> Create(
        [FromBody] CreateCurriculumRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var validationErrors = new List<ValidationItem>();
            foreach (var kvp in ModelState)
            {
                if (kvp.Value?.Errors != null)
                {
                    foreach (var error in kvp.Value.Errors)
                    {
                        validationErrors.Add(new ValidationItem(kvp.Key, error.ErrorMessage));
                    }
                }
            }
            return BadRequest(ValueDataResponse<Guid>.Failure("Invalid curriculum data", validationErrors));
        }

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

    [HttpPut("{id}")]
    public async Task<ActionResult<ValueDataResponse<bool>>> Update(
        Guid id,
        [FromBody] UpdateCurriculumRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var validationErrors = new List<ValidationItem>();
            foreach (var kvp in ModelState)
            {
                if (kvp.Value?.Errors != null)
                {
                    foreach (var error in kvp.Value.Errors)
                    {
                        validationErrors.Add(new ValidationItem(kvp.Key, error.ErrorMessage));
                    }
                }
            }
            return BadRequest(ValueDataResponse<bool>.Failure("Invalid curriculum data", validationErrors));
        }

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
        return Ok(ValueDataResponse<bool>.Success(success, "Curriculum updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ValueDataResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCurriculumCommand { Id = id };
        var success = await _commandDispatcher.DispatchAsync(command, cancellationToken);
        if (!success)
            return NotFound(ValueDataResponse<bool>.Failure("Curriculum not found"));
        return Ok(ValueDataResponse<bool>.Success(success, "Curriculum deleted successfully"));
    }
}
