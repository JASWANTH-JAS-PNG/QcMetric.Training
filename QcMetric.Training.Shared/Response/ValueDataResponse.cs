namespace QcMetric.Training.Shared.Response;

/// <summary>
/// Standard API response wrapper for single value responses
/// </summary>
/// <typeparam name="T">Response data type</typeparam>
public class ValueDataResponse<T> : DataResponse
{
    /// <summary>
    /// Response data
    /// </summary>
    public T? Result { get; set; }

    public ValueDataResponse()
    {
    }

    public ValueDataResponse(T result, bool isSuccess = true, int affectedRecords = 0, string endUserMessage = "success", List<object>? links = null, List<ValidationItem>? validationErrors = null, Exception? exception = null)
    {
        this.Result = result;
        this.IsSuccess = isSuccess;
        this.AffectedRecords = affectedRecords;
        this.EndUserMessage = endUserMessage;
        this.Links = links ?? new List<object>();
        this.ValidationErrors = validationErrors ?? new List<ValidationItem>();
        this.Exception = exception;
    }

    public static ValueDataResponse<T> Success(T result, string endUserMessage = "success")
        => new(result, true, 1, endUserMessage);

    public static ValueDataResponse<T> Failure(string endUserMessage, List<ValidationItem>? validationErrors = null, Exception? exception = null)
        => new(default!, false, 0, endUserMessage, null, validationErrors, exception);
}
