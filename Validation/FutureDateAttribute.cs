using System.ComponentModel.DataAnnotations;

namespace EventRegistrationAPI_ShawnPearce.Validation;

// Ensures that new events are scheduled in the future.
public class FutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value is DateTime eventDate &&
            eventDate > DateTime.Now)
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(
            ErrorMessage ?? "Event date must be in the future.");
    }
}
