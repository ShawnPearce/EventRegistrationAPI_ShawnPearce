using System.ComponentModel.DataAnnotations;
using EventRegistrationAPI_ShawnPearce.Validation;

namespace EventRegistrationAPI_ShawnPearce.DTOs;

// Receives and validates new event information.
public class CreateEventDto
{
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location is required.")]
    public string Location { get; set; } = string.Empty;

    [FutureDate(ErrorMessage = "Event date must be in the future.")]
    public DateTime EventDate { get; set; }

    [Range(1, 500, ErrorMessage = "Capacity must be between 1 and 500.")]
    public int Capacity { get; set; }
}
