namespace QcMetric.Training.Shared.Response;

/// <summary>
/// Standard API response wrapper for paginated list responses
/// </summary>
/// <typeparam name="T">Response data type</typeparam>
public class PaginatedListResponse<T> : DataResponse
{
    /// <summary>
    /// List of results for current page
    /// </summary>
    public List<T>? Result { get; set; }

    public PaginatedListResponse()
    {
        Result = new List<T>();
    }

    public PaginatedListResponse(List<T> items, int totalCount, bool isSuccess = true, string endUserMessage = "success")
    {
        Result = items;
        IsSuccess = isSuccess;
        AffectedRecords = totalCount;
        EndUserMessage = endUserMessage;
        Links = new List<object>();
        ValidationErrors = new List<ValidationItem>();
    }

    public static PaginatedListResponse<T> Success(List<T> items, int pageIndex, int pageSize, int totalCount, string endUserMessage = "success")
        => new(items, totalCount, true, endUserMessage);

    public static PaginatedListResponse<T> Failure(string endUserMessage = "Failed to retrieve data")
        => new(new List<T>(), 0, false, endUserMessage);
}
