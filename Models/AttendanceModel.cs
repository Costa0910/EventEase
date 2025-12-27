namespace EventEase.Models;

public class AttendanceModel
{
    public Guid RegistrationId { get; set; }
    public int EventId { get; set; }
    public bool IsPresent { get; set; }
    public DateTime? CheckInTime { get; set; }
}