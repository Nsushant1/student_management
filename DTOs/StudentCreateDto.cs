using System.ComponentModel.DataAnnotations;

namespace StudentManagement.DTOs;

// Shape of the JSON the client sends when creating a student.
// No Id / CreatedAt here: the database and server generate those,
// clients must not be able to set them.
public class StudentCreateDto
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
