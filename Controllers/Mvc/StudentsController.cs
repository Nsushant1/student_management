using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Services;
using StudentManagement.ViewModels;

namespace StudentManagement.Controllers.Mvc;

// Browser pages under /Students. Different namespace from the API controller,
// so both files may be named StudentsController without conflict:
//   API:  /api/students  -> Controllers.StudentsController (JSON)
//   MVC:  /Students      -> Controllers.Mvc.StudentsController (HTML)
public class StudentsController : Controller
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    // GET /Students?search=ana&page=1
    public async Task<IActionResult> Index(string? search, int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var result = await _studentService.GetAllAsync(search, page, pageSize);

        return View(new StudentListViewModel
        {
            Search = search,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            Students = result.Items
        });
    }

    // GET /Students/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var student = await _studentService.GetByIdAsync(id);
        if (student == null)
        {
            return NotFoundView(id);
        }
        return View(student);
    }

    // GET /Students/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new StudentFormViewModel());
    }

    // POST /Students/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentFormViewModel form)
    {
        // Server-side validation: [Required]/[EmailAddress]/[Range] filled ModelState.
        if (!ModelState.IsValid)
        {
            return View(form); // re-render with entered values + error messages
        }

        try
        {
            await _studentService.CreateAsync(ToCreateDto(form));
            TempData["Success"] = "Student created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (DuplicateEmailException ex)
        {
            // Same rule as the API's 409, shown next to the email field.
            ModelState.AddModelError(nameof(StudentFormViewModel.Email), ex.Message);
            return View(form);
        }
    }

    // GET /Students/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var student = await _studentService.GetByIdAsync(id);
        if (student == null)
        {
            return NotFoundView(id);
        }
        return View(ToFormViewModel(student));
    }

    // POST /Students/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(StudentFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        try
        {
            var updated = await _studentService.UpdateAsync(form.Id, ToUpdateDto(form));
            if (updated == null)
            {
                return NotFoundView(form.Id);
            }
            TempData["Success"] = "Student updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (DuplicateEmailException ex)
        {
            ModelState.AddModelError(nameof(StudentFormViewModel.Email), ex.Message);
            return View(form);
        }
    }

    // GET /Students/Delete/5 - confirmation page only, never deletes on GET
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _studentService.GetByIdAsync(id);
        if (student == null)
        {
            return NotFoundView(id);
        }
        return View(student);
    }

    // POST /Students/Delete/5 - the real deletion, protected by anti-forgery token
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _studentService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFoundView(id);
        }
        TempData["Success"] = "Student deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    // 404 status code + a friendly page
    private IActionResult NotFoundView(int id)
    {
        Response.StatusCode = 404;
        return View("NotFound", id);
    }

    private static StudentCreateDto ToCreateDto(StudentFormViewModel f) => new()
    {
        FirstName = f.FirstName,
        LastName = f.LastName,
        Email = f.Email,
        Phone = f.Phone,
        Age = f.Age,
        Address = f.Address
    };

    private static StudentUpdateDto ToUpdateDto(StudentFormViewModel f) => new()
    {
        FirstName = f.FirstName,
        LastName = f.LastName,
        Email = f.Email,
        Phone = f.Phone,
        Age = f.Age,
        Address = f.Address
    };

    private static StudentFormViewModel ToFormViewModel(StudentResponseDto s) => new()
    {
        Id = s.Id,
        FirstName = s.FirstName,
        LastName = s.LastName,
        Email = s.Email,
        Phone = s.Phone,
        Age = s.Age,
        Address = s.Address
    };
}
