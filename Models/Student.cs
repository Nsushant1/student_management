using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models;

// This class becomes a table in MySQL via Entity Framework Core.
// Each property becomes a column in the "Students" table.
public class Student
{
    // EF Core treats a property named "Id" as the auto-increment primary key.
    public int Id { get; set; }

    [Required, MaxLength(50)]      // NOT NULL, VARCHAR(50)
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]                // optional field (nullable)
    public string? Phone { get; set; }

    [Range(1, 120)]
    public int Age { get; set; }

    [MaxLength(200)]
    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
