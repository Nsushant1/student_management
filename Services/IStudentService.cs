using StudentManagement.DTOs;

namespace StudentManagement.Services;

// The contract: what the service CAN DO, without HOW it does it.
// The controller depends on this interface, not on the concrete class,
// which keeps the layers loosely coupled (easy to test and swap).
public interface IStudentService
{
    Task<PagedResult<StudentResponseDto>> GetAllAsync(string? search, int page, int pageSize);
    Task<StudentResponseDto?> GetByIdAsync(int id);
    Task<StudentResponseDto> CreateAsync(StudentCreateDto dto);
    Task<StudentResponseDto?> UpdateAsync(int id, StudentUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<DashboardStats> GetDashboardStatsAsync(int recentCount);
}
