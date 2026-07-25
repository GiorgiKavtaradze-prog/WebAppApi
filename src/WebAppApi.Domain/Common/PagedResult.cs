namespace WebAppApi.Domain.Common;

public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Data { get; }

    public int PageNumber { get; }

    public int PageSize { get; }

    public int TotalCount { get; }

    public int TotalPages { get; }

    public bool HasNextPage { get; }

    public bool HasPreviousPage { get; }

    public string Message { get; }

    public bool IsSuccess { get; }

    private PagedResult(
        IReadOnlyList<T> data,
        int pageNumber,
        int pageSize,
        int totalCount,
        string message,
        bool isSuccess)
    {
        Data = data;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalCount = totalCount;
        TotalPages = pageSize <= 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);
        HasNextPage = PageNumber < TotalPages;
        HasPreviousPage = PageNumber > 1;
        Message = message;
        IsSuccess = isSuccess;
    }

    public static PagedResult<T> Success(
        IReadOnlyList<T> data,
        int pageNumber,
        int pageSize,
        int totalCount,
        string message = "Data retrieved successfully")
        => new(data, pageNumber, pageSize, totalCount, message, true);

    public static PagedResult<T> Failure(string message, int pageNumber = 1, int pageSize = 10)
        => new([], pageNumber, pageSize, 0, message, false);
}
