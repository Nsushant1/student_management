using Microsoft.AspNetCore.Mvc;
using StudentManagement.Services;
using StudentManagement.ViewModels;

namespace StudentManagement.Controllers.Mvc;

// Browser pages for "/" (the dashboard). Lives in its own namespace so it can
// coexist with the API controllers without confusion.
public class DashboardController : Controller
{
    private readonly IStudentService _studentService;

    public DashboardController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    // GET /
    public async Task<IActionResult> Index()
    {
        var stats = await _studentService.GetDashboardStatsAsync(5);

        return View(new DashboardViewModel
        {
            TotalStudents = stats.TotalStudents,
            RecentStudents = stats.RecentStudents
        });
    }
}
