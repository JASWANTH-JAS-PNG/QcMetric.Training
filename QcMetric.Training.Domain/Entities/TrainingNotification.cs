using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Tracks all notifications sent for training assignments.
/// Covers assignment alerts, reminders, due-date warnings,
/// completion confirmations, expiry notices, retraining alerts.
/// </summary>
public class TrainingNotification : BaseEntity<Guid>
{
    // ===== Links =====

    /// <summary>FK to TrainingAssignment (optional)</summary>
    public Guid? AssignmentId { get; set; }

    /// <summary>FK to UserTrainingRecord (optional)</summary>
    public Guid? RecordId { get; set; }

    /// <summary>Recipient user ID</summary>
    public string UserId { get; set; } = string.Empty;

    // ===== Notification Metadata =====

    /// <summary>Type: Assignment, Reminder, DueDateApproaching, Overdue, Completion, ExpiryWarning, Expired, Retraining, Cancellation</summary>
    public string NotificationType { get; set; } = "Assignment";

    /// <summary>Channel: InApp, Email, SMS, Push</summary>
    public string NotificationChannel { get; set; } = "InApp";

    /// <summary>Notification title</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Message body (can be HTML)</summary>
    public string? MessageBody { get; set; }

    // ===== Status Tracking =====

    /// <summary>Status: Pending, Queued, Sent, Delivered, Read, Failed, Cancelled</summary>
    public string Status { get; set; } = "Pending";

    // ===== Timestamps =====

    /// <summary>When to send (for scheduled notifications)</summary>
    public DateTime? ScheduledAt { get; set; }

    /// <summary>When the notification was sent</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>When the notification was delivered</summary>
    public DateTime? DeliveredAt { get; set; }

    /// <summary>When the notification was read</summary>
    public DateTime? ReadAt { get; set; }

    // ===== Retry Handling =====

    /// <summary>Reason for failure</summary>
    public string? FailureReason { get; set; }

    /// <summary>Number of retries attempted</summary>
    public int RetryCount { get; set; }

    /// <summary>Maximum number of retries</summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>When to retry next</summary>
    public DateTime? NextRetryAt { get; set; }

    // ===== Navigation Properties =====

    /// <summary>The parent assignment</summary>
    public TrainingAssignment? Assignment { get; set; }

    /// <summary>The parent training record</summary>
    public UserTrainingRecord? Record { get; set; }
}
