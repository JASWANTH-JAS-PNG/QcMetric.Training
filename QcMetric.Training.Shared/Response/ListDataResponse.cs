namespace QcMetric.Training.Shared.Response;

/// <summary>
/// Standard API response wrapper for list responses (non-paginated)
/// </summary>
/// <typeparam name="T">Response data type</typeparam>
public class ListDataResponse<T> : DataResponse
{
    /// <summary>
    /// List of results
    /// </summary>
    public List<T>? Result { get; set; }

    public ListDataResponse()
    {
        this.Result = new List<T>();
    }

    public ListDataResponse(List<T> result, bool isSuccess = true, int affectedRecords = 0, string endUserMessage = "success", List<object>? links = null, List<ValidationItem>? validationErrors = null, Exception? exception = null)
    {
        this.Result = result;
        this.IsSuccess = isSuccess;
        this.AffectedRecords = affectedRecords;
        this.EndUserMessage = endUserMessage;
        this.Links = links ?? new List<object>();
        this.ValidationErrors = validationErrors ?? new List<ValidationItem>();
        this.Exception = exception;
    }

    public static ListDataResponse<T> Success(List<T> result, string endUserMessage = "success")
        => new(result, true, result.Count, endUserMessage);

    public static ListDataResponse<T> Failure(string endUserMessage, List<ValidationItem>? validationErrors = null, Exception? exception = null)
        => new(new List<T>(), false, 0, endUserMessage, null, validationErrors, exception);
}
