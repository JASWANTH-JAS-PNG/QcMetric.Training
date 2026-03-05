using QcMetric.Training.Domain.Common;
using QcMetric.Training.Domain.Enums;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Exam/Assessment entity - For managing training exams and assessments
/// </summary>
public class Exam : BaseEntity<Guid>
{
    /// <summary>
    /// Exam code (e.g., EXAM-001, EXAM-002) - Auto-generated
    /// </summary>
    public string ExamCode { get; set; } = string.Empty;

    /// <summary>
    /// Exam name/title
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Exam description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Category ID (linked to training category)
    /// </summary>
    public Guid? CategoryId { get; set; }

    /// <summary>
    /// Category name (denormalized for display)
    /// </summary>
    public string? CategoryName { get; set; }

    /// <summary>
    /// Functionality/purpose of the exam (e.g., Training, Certification, Evaluation)
    /// </summary>
    public string? Functionality { get; set; }

    /// <summary>
    /// Timer duration in minutes (0 = no timer)
    /// </summary>
    public int TimerDuration { get; set; } = 30;

    /// <summary>
    /// Maximum number of attempts allowed
    /// </summary>
    public int MaxAttempts { get; set; } = 3;

    /// <summary>
    /// Passing percentage (0-100)
    /// </summary>
    public decimal PassingPercentage { get; set; } = 75;

    /// <summary>
    /// Whether question order should be randomized
    /// </summary>
    public bool QuestionRandomization { get; set; } = false;

    /// <summary>
    /// Whether to allow back navigation during exam
    /// </summary>
    public bool AllowBackNavigation { get; set; } = true;

    /// <summary>
    /// Whether to show correct answers after submission
    /// </summary>
    public bool ShowCorrectAnswers { get; set; } = false;

    /// <summary>
    /// Whether to show score immediately after submission
    /// </summary>
    public bool ShowScoreImmediately { get; set; } = true;

    #region Anti-Cheating Controls

    /// <summary>
    /// Prevents trainees from switching browser tabs or windows during the exam
    /// </summary>
    public bool TabSwitchLock { get; set; } = false;

    /// <summary>
    /// Prevents copying exam content or pasting external content into answers
    /// </summary>
    public bool DisableCopyPaste { get; set; } = false;

    /// <summary>
    /// Randomizes the order of answer options for objective questions
    /// </summary>
    public bool RandomOptionOrdering { get; set; } = false;

    /// <summary>
    /// Forces the exam to run in full-screen mode
    /// </summary>
    public bool FullScreenMode { get; set; } = false;

    #endregion

    /// <summary>
    /// Number of questions to randomly select from the question pool (when QuestionRandomization is enabled)
    /// </summary>
    public int? NumberOfQuestionsInExam { get; set; }

    /// <summary>
    /// Exam status
    /// </summary>
    public ExamStatus Status { get; set; } = ExamStatus.Draft;

    /// <summary>
    /// Number of questions in the exam
    /// </summary>
    public int QuestionCount { get; set; } = 0;

    /// <summary>
    /// Total points for all questions
    /// </summary>
    public decimal TotalPoints { get; set; } = 0;

    /// <summary>
    /// Number of trainings this exam is linked to
    /// </summary>
    public int LinkedTrainingsCount { get; set; } = 0;

    /// <summary>
    /// Version of the exam
    /// </summary>
    public string Version { get; set; } = "1.0";

    /// <summary>
    /// Display order for sorting
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Is the exam active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Is the exam archived
    /// </summary>
    public bool IsArchived { get; set; } = false;

    /// <summary>
    /// When the exam was archived (UTC)
    /// </summary>
    public DateTime? ArchivedAt { get; set; }

    /// <summary>
    /// User who archived the exam
    /// </summary>
    public string? ArchivedBy { get; set; }

    /// <summary>
    /// Notes/reason for archiving
    /// </summary>
    public string? ArchiveNotes { get; set; }

    /// <summary>
    /// Navigation property - Questions
    /// </summary>
    public virtual ICollection<ExamQuestion> Questions { get; set; } = new List<ExamQuestion>();

    /// <summary>
    /// Navigation property - Exam Categories (many-to-many with categories/subcategories)
    /// </summary>
    public virtual ICollection<ExamCategory> ExamCategories { get; set; } = new List<ExamCategory>();
}
