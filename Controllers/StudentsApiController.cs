using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Services;

namespace StudentManagement.Controllers;

// [ApiController] turns model validation on: invalid DTOs automatically
// get HTTP 400 with a list of the failed fields - no manual checking needed.
//
// Named StudentsApiController (not StudentsController) on purpose: Razor's
// asp-action tag helpers resolve links by controller name. If two controllers
// share the name "Students", UI buttons like Delete/Create can resolve to the
// API's routes (/api/students/...) instead of the page routes (/Students/...).
[ApiController]
[Route("api/students")] // every action lives under /api/students
public class StudentsApiController : ControllerBase
{
    private readonly IStudentService _studentService;

    // Constructor injection: the framework provides the service we registered.
    public StudentsApiController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    // GET /api/students?search=ali&page=2&pageSize=5
    [HttpGet]
    public async Task<ActionResult<PagedResult<StudentResponseDto>>> GetAll(
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        // Clamp the inputs so bad query strings can't fetch the whole table.
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var result = await _studentService.GetAllAsync(search, page, pageSize);
        return Ok(result); // 200
    }

    // GET /api/students/5  - "{id:int}" rejects non-number ids with 404 (no match)
    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id)
    {
        var student = await _studentService.GetByIdAsync(id);
        if (student == null)
        {
            return NotFound(new { message = $"Student with id {id} was not found." }); // 404
        }
        return Ok(student); // 200
    }

    // POST /api/students
    [HttpPost]
    public async Task<ActionResult<StudentResponseDto>> Create(StudentCreateDto dto)
    {
        try
        {
            var created = await _studentService.CreateAsync(dto);
            // 201 Created + a Location header pointing to /api/students/{newId}
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (DuplicateEmailException ex)
        {
            return Conflict(new { message = ex.Message }); // 409
        }
    }

    // PUT /api/students/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> Update(int id, StudentUpdateDto dto)
    {
        try
        {
            var updated = await _studentService.UpdateAsync(id, dto);
            if (updated == null)
            {
                return NotFound(new { message = $"Student with id {id} was not found." }); // 404
            }
            return Ok(updated); // 200
        }
        catch (DuplicateEmailException ex)
        {
            return Conflict(new { message = ex.Message }); // 409
        }
    }

    // DELETE /api/students/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _studentService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Student with id {id} was not found." }); // 404
        }
        return NoContent(); // 204: success, nothing left to return
    }
}
