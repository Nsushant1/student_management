using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.DTOs;
using StudentManagement.Models;

namespace StudentManagement.Services;

// All business logic and all database access live here.
// The controller only decides what HTTP response to send.
public class StudentService : IStudentService
{
    private readonly AppDbContext _context;

    // Constructor injection: ASP.NET Core automatically hands us a DbContext.
    public StudentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<StudentResponseDto>> GetAllAsync(string? search, int page, int pageSize)
    {
        // AsNoTracking: read-only query, EF skips change tracking (faster).
        var query = _context.Students.AsNoTracking().AsQueryable();

        // Optional search across first name, last name and email.
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s =>
                s.FirstName.ToLower().Contains(term) ||
                s.LastName.ToLower().Contains(term) ||
                s.Email.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync();

        // Pagination: Skip((page-1)*size) jumps past earlier pages,
        // Take(size) fetches only one page of rows.
        var items = await query
            .OrderBy(s => s.Id) // stable order so pages don't shuffle
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new StudentResponseDto
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                Phone = s.Phone,
                Age = s.Age,
                Address = s.Address,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            })
            .ToListAsync();

        return new PagedResult<StudentResponseDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<StudentResponseDto?> GetByIdAsync(int id)
    {
        var student = await _context.Students.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        return student == null ? null : MapToDto(student);
    }

    public async Task<StudentResponseDto> CreateAsync(StudentCreateDto dto)
    {
        // Business rule: email must be unique.
        var emailTaken = await _context.Students
            .AnyAsync(s => s.Email.ToLower() == dto.Email.Trim().ToLower());
        if (emailTaken)
        {
            throw new DuplicateEmailException(dto.Email);
        }

        var student = new Student
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.Trim(),
            Phone = dto.Phone?.Trim(),
            Age = dto.Age,
            Address = dto.Address?.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Students.Add(student);          // mark for INSERT
        await _context.SaveChangesAsync();       // actually execute the SQL

        return MapToDto(student);
    }

    public async Task<StudentResponseDto?> UpdateAsync(int id, StudentUpdateDto dto)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return null; // controller turns null into 404
        }

        // Same email may not belong to a DIFFERENT student.
        var emailTaken = await _context.Students
            .AnyAsync(s => s.Email.ToLower() == dto.Email.Trim().ToLower() && s.Id != id);
        if (emailTaken)
        {
            throw new DuplicateEmailException(dto.Email);
        }

        student.FirstName = dto.FirstName.Trim();
        student.LastName = dto.LastName.Trim();
        student.Email = dto.Email.Trim();
        student.Phone = dto.Phone?.Trim();
        student.Age = dto.Age;
        student.Address = dto.Address?.Trim();
        student.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(); // EF builds the UPDATE for changed fields only

        return MapToDto(student);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return false; // controller turns false into 404
        }

        _context.Students.Remove(student); // mark for DELETE
        await _context.SaveChangesAsync();

        return true;
    }

    // One query pair for the dashboard page: total count + newest students.
    public async Task<DashboardStats> GetDashboardStatsAsync(int recentCount)
    {
        var totalStudents = await _context.Students.CountAsync();

        var recentStudents = await _context.Students.AsNoTracking()
            .OrderByDescending(s => s.Id) // newest first
            .Take(recentCount)
            .ToListAsync();

        return new DashboardStats
        {
            TotalStudents = totalStudents,
            RecentStudents = recentStudents.Select(MapToDto).ToList()
        };
    }

    // Manual entity-to-DTO mapping. Simple, explicit, beginner-friendly.
    private static StudentResponseDto MapToDto(Student s) => new()
    {
        Id = s.Id,
        FirstName = s.FirstName,
        LastName = s.LastName,
        Email = s.Email,
        Phone = s.Phone,
        Age = s.Age,
        Address = s.Address,
        CreatedAt = s.CreatedAt,
        UpdatedAt = s.UpdatedAt
    };
}
