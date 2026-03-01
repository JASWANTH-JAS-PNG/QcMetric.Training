using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to update a classroom
/// </summary>
public class UpdateClassroomRequest
{
    [Required(ErrorMessage = "Classroom ID is required")]
    public Guid Id { get; set; }

    /// <summary>Override training title</summary>
    [MaxLength(200, ErrorMessage = "Training title cannot exceed 200 characters")]
    public string? TrainingTitle { get; set; }

    /// <summary>Override training code</summary>
    [MaxLength(50, ErrorMessage = "Training code cannot exceed 50 characters")]
    public string? TrainingCode { get; set; }

    /// <summary>Override description</summary>
    [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string? Description { get; set; }

    [MaxLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters")]
    public string? Notes { get; set; }

    /// <summary>Override department</summary>
    [MaxLength(200, ErrorMessage = "Department cannot exceed 200 characters")]
    public string? Department { get; set; }

    /// <summary>Override category name</summary>
    [MaxLength(200, ErrorMessage = "Category cannot exceed 200 characters")]
    public string? Category { get; set; }

    /// <summary>Override delivery mode. Options: Instructor-led, Virtual, Self-Learning, On Job Training, Blended</summary>
    [MaxLength(100, ErrorMessage = "Delivery mode cannot exceed 100 characters")]
    public string? DeliveryMode { get; set; }

    public List<TrainerRequest>? Trainers { get; set; }

    public List<UpdateSessionRequest>? Sessions { get; set; }
}
