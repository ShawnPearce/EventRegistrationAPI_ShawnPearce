using System.ComponentModel.DataAnnotations;

namespace EventRegistrationAPI_ShawnPearce.DTOs;

// Receives and validates new registration information.
public class CreateRegistrationDto
{
    [Required(ErrorMessage = "Student name is required.")]
    public string StudentName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    public string Email { get; set; } = string.Empty;
}
