namespace AnkaVPS.Web.Models;

/// <summary>
/// Liste sayfalama bağlantıları ve gösterim aralığı için görünüm verilerini taşır.
/// </summary>
public class PaginationViewModel
{
    public const int DefaultPageSize = 20;

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = DefaultPageSize;
    public int TotalCount { get; set; }

    public int TotalPages => TotalCount == 0 ? 1 : (TotalCount - 1) / PageSize + 1;
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
    public long FirstItemNumber => TotalCount == 0 ? 0 : (long)(PageNumber - 1) * PageSize + 1;
    public long LastItemNumber => Math.Min((long)PageNumber * PageSize, TotalCount);
}
