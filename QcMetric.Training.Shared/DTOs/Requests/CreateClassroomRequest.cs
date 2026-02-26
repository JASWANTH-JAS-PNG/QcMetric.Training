using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to create a new classroom
/// </summary>
public class CreateClassroomRequest
{
    [Required(ErrorMessage = "Training ID is required")]
    public Guid TrainingId { get; set; }

    [MaxLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters")]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "At least one trainer must be assigned")]
    [MinLength(1, ErrorMessage = "At least one trainer must be assigned")]
    public List<TrainerRequest> Trainers { get; set; } = new();

    [Required(ErrorMessage = "At least one session must be created")]
    [MinLength(1, ErrorMessage = "At least one session must be created")]
    public List<CreateSessionRequest> Sessions { get; set; } = new();
}

/// <summary>
/// Trainer information for classroom assignment
/// </summary>
public class TrainerRequest
{
    [Required(ErrorMessage = "Trainer ID is required")]
    public string TrainerId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Trainer name is required")]
    [MaxLength(200, ErrorMessage = "Trainer name cannot exceed 200 characters")]
    public string TrainerName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email format")]
    [MaxLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
    public string? TrainerEmail { get; set; }

    [MaxLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
    public string? Department { get; set; }

    [MaxLength(50, ErrorMessage = "Phone number cannot exceed 50 characters")]
    public string? PhoneNumber { get; set; }
}
