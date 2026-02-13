namespace QcMetric.Training.Domain.Enums;

/// <summary>
/// Question type enumeration
/// </summary>
public enum QuestionType
{
    /// <summary>
    /// Multiple choice question with single correct answer (MCQ)
    /// </summary>
    SingleChoice = 1,

    /// <summary>
    /// Multiple choice question with multiple correct answers (Multi Select)
    /// </summary>
    MultipleChoice = 2,

    /// <summary>
    /// True/False question
    /// </summary>
    TrueFalse = 3,

    /// <summary>
    /// Short answer text question
    /// </summary>
    ShortAnswer = 4,

    /// <summary>
    /// Long answer/essay question
    /// </summary>
    Essay = 5,

    /// <summary>
    /// Fill in the blank question (numbers only)
    /// </summary>
    FillInBlank = 6,

    /// <summary>
    /// Matching question - match left column to right column
    /// </summary>
    Matching = 7,

    /// <summary>
    /// Arrange in order - drag and drop items into correct sequence
    /// </summary>
    ArrangeInOrder = 8
}
