namespace StudentManagement.DTOs;

// Generic wrapper for paginated lists. The <T> means it can wrap
// any item type - here we use it as PagedResult<StudentResponseDto>.
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }

    // Calculated (not stored): e.g. 25 students / page size 10 = 3 pages.
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
}
