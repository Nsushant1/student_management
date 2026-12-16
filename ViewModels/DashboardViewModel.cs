using StudentManagement.DTOs;

namespace StudentManagement.ViewModels;

// ViewModels are shapes built FOR a specific page (like DTOs are for HTTP).
// They never get bound to the database directly.
public class DashboardViewModel
{
    public int TotalStudents { get; set; }
    public List<StudentResponseDto> RecentStudents { get; set; } = new();
}
