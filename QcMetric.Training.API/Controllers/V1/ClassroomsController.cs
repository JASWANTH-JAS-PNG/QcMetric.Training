using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.Classroom.Commands;
using QcMetric.Training.Application.Features.Classroom.Queries;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.API.Controllers.V1;

/// <summary>
/// Controller for classroom management operations
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class ClassroomsController : ControllerBase
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ILogger<ClassroomsController> _logger;

    public ClassroomsController(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        ILogger<ClassroomsController> logger)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _logger = logger;
    }

    /// <summary>
    /// Get classroom dashboard summary statistics
    /// </summary>
    /// <returns>Summary statistics including total, scheduled, completed classrooms</returns>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ValueDataResponse<ClassroomSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ValueDataResponse<ClassroomSummaryDto>>> GetSummary(
        CancellationToken cancellationToken)
    {
        var query = new GetClassroomSummaryQuery();
        var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
        return Ok(ValueDataResponse<ClassroomSummaryDto>.Success(result, "Classroom summary retrieved successfully"));
    }

    /// <summary>
    /// Get all classrooms with optional filtering
    /// </summary>
    /// <param name="searchTerm">Search term for training title or code</param>
    /// <param name="status">Filter by status (Draft, Scheduled, InProgress, Completed, Cancelled)</param>
    /// <param name="category">Filter by category</param>
    /// <param name="department">Filter by department</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of classrooms</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ListDataResponse<ClassroomListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ListDataResponse<ClassroomListDto>>> GetAll(
        [FromQuery] string? searchTerm,
        [FromQuery] string? status,
        [FromQuery] string? category,
        [FromQuery] string? department,
        CancellationToken cancellationToken)
    {
        var query = new GetAllClassroomsQuery
        {
            SearchTerm = searchTerm,
            Status = status,
            Category = category,
            Department = department
        };

        var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
        return Ok(ListDataResponse<ClassroomListDto>.Success(result, "Classrooms retrieved successfully"));
    }

    /// <summary>
    /// Get paginated classrooms
    /// </summary>
    /// <param name="pageIndex">Page number (1-based)</param>
    /// <param name="pageSize">Number of items per page</param>
    /// <param name="searchTerm">Search term for training title or code</param>
    /// <param name="status">Filter by status</param>
    /// <param name="category">Filter by category</param>
    /// <param name="department">Filter by department</param>
    /// <param name="sortBy">Field to sort by (e.g. TrainingTitle, StartDate, Status)</param>
    /// <param name="sortDirection">Sort direction: asc or desc (default: asc)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of classrooms</returns>
    [HttpGet("paginated")]
    [ProducesResponseType(typeof(PaginatedListResponse<ClassroomListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<ClassroomListDto>>> GetPaginated(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? status = null,
        [FromQuery] string? category = null,
        [FromQuery] string? department = null,
        [FromQuery] string? sortBy = "CreatedAt",
        [FromQuery] string? sortDirection = "desc",
        CancellationToken cancellationToken = default)
    {
        var query = new GetPaginatedClassroomsQuery
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SearchTerm = searchTerm,
            Status = status,
            Category = category,
            Department = department,
            SortBy = sortBy,
            SortDirection = sortDirection
        };

        var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);

        return Ok(PaginatedListResponse<ClassroomListDto>.Success(
            result.Items,
            pageIndex,
            pageSize,
            result.TotalCount,
            "Classrooms retrieved successfully"));
    }

    /// <summary>
    /// Get a classroom by ID
    /// </summary>
    /// <param name="id">Classroom ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Classroom details with sessions and participants</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<ClassroomDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<ClassroomDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<ClassroomDto>>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetClassroomByIdQuery { Id = id };
        var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);

        if (result == null)
        {
            return NotFound(ValueDataResponse<ClassroomDto>.Failure("Classroom not found"));
        }

        return Ok(ValueDataResponse<ClassroomDto>.Success(result, "Classroom retrieved successfully"));
    }

    /// <summary>
    /// Get all participants for a specific session
    /// </summary>
    /// <param name="classroomId">Classroom ID</param>
    /// <param name="sessionId">Session ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of participants assigned to the session</returns>
    [HttpGet("{classroomId}/sessions/{sessionId}/participants")]
    [ProducesResponseType(typeof(ListDataResponse<ClassroomParticipantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ListDataResponse<ClassroomParticipantDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ListDataResponse<ClassroomParticipantDto>>> GetSessionParticipants(
        Guid classroomId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var query = new GetSessionParticipantsQuery 
        { 
            ClassroomId = classroomId,
            SessionId = sessionId
        };

        var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);

        if (result == null || result.Count == 0)
        {
            return Ok(ListDataResponse<ClassroomParticipantDto>.Success(
                new List<ClassroomParticipantDto>(), 
                "No participants found for this session"));
        }

        return Ok(ListDataResponse<ClassroomParticipantDto>.Success(
            result, 
            $"{result.Count} participant(s) retrieved successfully"));
    }

    /// <summary>
    /// Mark attendance for session participants
    /// </summary>
    /// <param name="classroomId">Classroom ID</param>
    /// <param name="sessionId">Session ID</param>
    /// <param name="request">Attendance records to mark</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of attendance records created</returns>
    [HttpPost("{classroomId}/sessions/{sessionId}/attendance")]
    [ProducesResponseType(typeof(ListDataResponse<ClassroomAttendanceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ListDataResponse<ClassroomAttendanceDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ListDataResponse<ClassroomAttendanceDto>>> MarkAttendance(
        Guid classroomId,
        Guid sessionId,
        [FromBody] MarkAttendanceRequest request,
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
                        var errorMessage = string.IsNullOrEmpty(error.ErrorMessage)
                            ? error.Exception?.Message ?? "Invalid value"
                            : error.ErrorMessage;
                        validationErrors.Add(new ValidationItem(kvp.Key, errorMessage));
                    }
                }
            }

            return BadRequest(ListDataResponse<ClassroomAttendanceDto>.Failure(
                "Invalid attendance data. Please check the request body.",
                validationErrors));
        }

        var command = new MarkAttendanceCommand
        {
            ClassroomId = classroomId,
            SessionId = sessionId,
            AttendanceRecords = request.AttendanceRecords
        };

        var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

        return Ok(ListDataResponse<ClassroomAttendanceDto>.Success(
            result,
            $"Attendance marked successfully for {result.Count} participant(s)"));
    }

    /// <summary>
    /// Reassign a participant from one session to another within the same classroom
    /// </summary>
    /// <param name="classroomId">ID of the classroom</param>
    /// <param name="participantId">ID of the participant to reassign</param>
    /// <param name="request">Reassignment request with session details and reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpPost("{classroomId}/participants/{participantId}/reassign")]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> ReassignParticipant(
        Guid classroomId,
        Guid participantId,
        [FromBody] ReassignParticipantRequest request,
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
                        var errorMessage = string.IsNullOrEmpty(error.ErrorMessage)
                            ? error.Exception?.Message ?? "Invalid value"
                            : error.ErrorMessage;
                        validationErrors.Add(new ValidationItem(kvp.Key, errorMessage));
                    }
                }
            }

            return BadRequest(ValueDataResponse<bool>.Failure(
                "Invalid reassignment request. Please check the request body.",
                validationErrors));
        }

        try
        {
            var command = new ReassignParticipantCommand
            {
                ClassroomId = classroomId,
                ParticipantId = participantId,
                CurrentSessionId = request.CurrentSessionId,
                NewSessionId = request.NewSessionId,
                Reason = request.Reason
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            return Ok(ValueDataResponse<bool>.Success(
                result,
                "Participant reassigned successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ValueDataResponse<bool>.Failure(ex.Message));
        }
    }

    /// <summary>
    /// Soft delete (remove) a participant from a session
    /// </summary>
    /// <param name="classroomId">ID of the classroom</param>
    /// <param name="sessionId">ID of the session</param>
    /// <param name="participantId">ID of the participant to delete</param>
    /// <param name="reason">Optional reason for deletion</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpDelete("{classroomId}/sessions/{sessionId}/participants/{participantId}")]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> DeleteSessionParticipant(
        Guid classroomId,
        Guid sessionId,
        Guid participantId,
        [FromQuery] string? reason = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var command = new DeleteSessionParticipantCommand
            {
                ClassroomId = classroomId,
                SessionId = sessionId,
                ParticipantId = participantId,
                Reason = reason
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            return Ok(ValueDataResponse<bool>.Success(
                result,
                "Participant successfully removed from session"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ValueDataResponse<bool>.Failure(ex.Message));
        }
    }

    /// <summary>
    /// Update the status of a classroom
    /// </summary>
    /// <param name="id">Classroom ID</param>
    /// <param name="request">Status update request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> UpdateStatus(
        Guid id,
        [FromBody] UpdateClassroomStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.ClassroomId)
        {
            return BadRequest(ValueDataResponse<bool>.Failure("ID mismatch"));
        }

        if (!ModelState.IsValid)
        {
            var validationErrors = new List<ValidationItem>();
            foreach (var kvp in ModelState)
            {
                if (kvp.Value?.Errors != null)
                {
                    foreach (var error in kvp.Value.Errors)
                    {
                        var errorMessage = string.IsNullOrEmpty(error.ErrorMessage)
                            ? error.Exception?.Message ?? "Invalid value"
                            : error.ErrorMessage;
                        validationErrors.Add(new ValidationItem(kvp.Key, errorMessage));
                    }
                }
            }

            return BadRequest(ValueDataResponse<bool>.Failure(
                "Invalid status update request. Please check the request body.",
                validationErrors));
        }

        try
        {
            var command = new UpdateClassroomStatusCommand
            {
                ClassroomId = request.ClassroomId,
                Status = request.Status
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result)
            {
                return NotFound(ValueDataResponse<bool>.Failure("Classroom not found"));
            }

            return Ok(ValueDataResponse<bool>.Success(true, "Classroom status updated successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ValueDataResponse<bool>.Failure(ex.Message));
        }
    }

    /// <summary>
    /// Create a new classroom with sessions
    /// </summary>
    /// <param name="request">Classroom creation request with trainers and sessions</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created classroom ID</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ValueDataResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValueDataResponse<Guid>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<Guid>>> Create(
        [FromBody] CreateClassroomRequest request,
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
                        var errorMessage = string.IsNullOrEmpty(error.ErrorMessage)
                            ? error.Exception?.Message ?? "Invalid value"
                            : error.ErrorMessage;
                        validationErrors.Add(new ValidationItem(kvp.Key, errorMessage));
                    }
                }
            }

            return BadRequest(ValueDataResponse<Guid>.Failure(
                "Invalid classroom data. Please check the request body.",
                validationErrors));
        }

        try
        {
            var command = new CreateClassroomCommand
            {
                TrainingId = request.TrainingId,
                TrainingTitle = request.TrainingTitle,
                TrainingCode = request.TrainingCode,
                Description = request.Description,
                Notes = request.Notes,
                Category = request.Category,
                DeliveryMode = request.DeliveryMode,
                Trainers = request.Trainers,
                Sessions = request.Sessions
            };

            var classroomId = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = classroomId },
                ValueDataResponse<Guid>.Success(classroomId, "Classroom created successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ValueDataResponse<Guid>.Failure(ex.Message));
        }
    }

    /// <summary>
    /// Update an existing classroom
    /// </summary>
    /// <param name="id">Classroom ID</param>
    /// <param name="request">Classroom update request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Update(
        Guid id,
        [FromBody] UpdateClassroomRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return BadRequest(ValueDataResponse<bool>.Failure("ID mismatch"));
        }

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

            return BadRequest(ValueDataResponse<bool>.Failure(
                "Invalid classroom data. Please check the request body.",
                validationErrors));
        }

        try
        {
            var command = new UpdateClassroomCommand
            {
                Id = request.Id,
                TrainingTitle = request.TrainingTitle,
                TrainingCode = request.TrainingCode,
                Description = request.Description,
                Notes = request.Notes,
                Department = request.Department,
                Category = request.Category,
                DeliveryMode = request.DeliveryMode,
                Trainers = request.Trainers,
                Sessions = request.Sessions
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result)
            {
                return NotFound(ValueDataResponse<bool>.Failure("Classroom not found"));
            }

            return Ok(ValueDataResponse<bool>.Success(true, "Classroom updated successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ValueDataResponse<bool>.Failure(ex.Message));
        }
    }

    /// <summary>
    /// Delete a classroom (soft delete)
    /// </summary>
    /// <param name="id">Classroom ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var command = new SoftDeleteClassroomCommand { Id = id };
        var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

        if (!result)
        {
            return NotFound(ValueDataResponse<bool>.Failure("Classroom not found"));
        }

        return Ok(ValueDataResponse<bool>.Success(true, "Classroom deleted successfully"));
    }

    /// <summary>
    /// Schedule a classroom (move from Draft to Scheduled)
    /// </summary>
    /// <param name="id">Classroom ID</param>
    /// <param name="request">Schedule request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpPost("{id}/schedule")]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Schedule(
        Guid id,
        [FromBody] ScheduleClassroomRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.ClassroomId)
        {
            return BadRequest(ValueDataResponse<bool>.Failure("ID mismatch"));
        }

        try
        {
            var command = new ScheduleClassroomCommand
            {
                ClassroomId = request.ClassroomId,
                SendNotifications = request.SendNotifications
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result)
            {
                return NotFound(ValueDataResponse<bool>.Failure("Classroom not found"));
            }

            return Ok(ValueDataResponse<bool>.Success(true, "Classroom scheduled successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ValueDataResponse<bool>.Failure(ex.Message));
        }
    }

    /// <summary>
    /// Cancel a classroom
    /// </summary>
    /// <param name="id">Classroom ID</param>
    /// <param name="request">Cancellation request with reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpPost("{id}/cancel")]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Cancel(
        Guid id,
        [FromBody] CancelClassroomRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.ClassroomId)
        {
            return BadRequest(ValueDataResponse<bool>.Failure("ID mismatch"));
        }

        try
        {
            var command = new CancelClassroomCommand
            {
                ClassroomId = request.ClassroomId,
                Reason = request.Reason,
                SendNotifications = request.SendNotifications
            };

            var result = await _commandDispatcher.DispatchAsync(command, cancellationToken);

            if (!result)
            {
                return NotFound(ValueDataResponse<bool>.Failure("Classroom not found"));
            }

            return Ok(ValueDataResponse<bool>.Success(true, "Classroom cancelled successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ValueDataResponse<bool>.Failure(ex.Message));
        }
    }
}
