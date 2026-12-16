namespace StudentManagement.DTOs;

// Everything the dashboard page needs, fetched in one service call.
public class DashboardStats
{
    public int TotalStudents { get; set; }
    public List<StudentResponseDto> RecentStudents { get; set; } = new();
}
