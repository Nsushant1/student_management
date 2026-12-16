using StudentManagement.DTOs;

namespace StudentManagement.ViewModels;

// Carries the table rows PLUS the state needed to render search + pagination.
public class StudentListViewModel
{
    public string? Search { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public List<StudentResponseDto> Students { get; set; } = new();

    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
}
