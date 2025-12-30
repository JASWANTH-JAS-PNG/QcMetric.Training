using System.Text.Json.Serialization;

namespace QcMetric.Training.Shared.Response;

/// <summary>
/// Represents a standardized response for data operations
/// </summary>
public class DataResponse
{
    /// <summary>
    /// Gets or sets a value indicating whether the operation was successful
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Gets or sets the number of records affected by the operation
    /// </summary>
    public int AffectedRecords { get; set; }

    /// <summary>
    /// Gets or sets the message to display to the end user
    /// </summary>
    public string? EndUserMessage { get; set; }

    /// <summary>
    /// Gets or sets the collection of related links
    /// </summary>
    public List<object> Links { get; set; }

    /// <summary>
    /// Gets or sets the collection of validation errors
    /// </summary>
    public List<ValidationItem> ValidationErrors { get; set; }

    /// <summary>
    /// Gets or sets the exception that occurred during the operation, if any.
    /// This property is for internal use only and is not serialized to JSON responses.
    /// Exception details are provided in the ValidationErrors collection instead.
    /// </summary>
    [JsonIgnore] // Never serialize Exception - contains non-serializable properties (MethodBase)
    public Exception? Exception { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DataResponse"/> class
    /// </summary>
    public DataResponse()
    {
        IsSuccess = false;
        AffectedRecords = 0;
        Links = new List<object>();
        ValidationErrors = new List<ValidationItem>();
    }
}
