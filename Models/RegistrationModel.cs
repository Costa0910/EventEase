public class RegistrationModel
{
    public Guid RegistrationId { get; set; } = Guid.NewGuid();
    public int EventId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int NumberOfAttendees { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
}