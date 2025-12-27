using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class RegistrationModel
{
    public Guid RegistrationId { get; set; } = Guid.NewGuid();

    [Required] [Range(1, int.MaxValue)] public int EventId { get; set; }

    [Required(ErrorMessage = "Name of event require")]
    [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required] [Range(1, 15)] public int NumberOfAttendees { get; set; } = 1;

    public DateTime Timestamp { get; set; } = DateTime.Now;
}