using System.ComponentModel.DataAnnotations;

namespace StudentManagement.ViewModels;

// One ViewModel for both the Create and Edit forms (Id = 0 means "creating").
// Same validation rules as the DTOs, so the UI and API behave identically.
public class StudentFormViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    [Display(Name = "Last Name")]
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
