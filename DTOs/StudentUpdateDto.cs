using System.ComponentModel.DataAnnotations;

namespace StudentManagement.DTOs;

// Same shape as create (PUT = full replace), but still no Id:
// the id comes from the URL, not the body.
public class StudentUpdateDto
{
    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }

    [Range(1, 120)]
    public int Age { get; set; }

    [MaxLength(200)]
    public string? Address { get; set; }
}
