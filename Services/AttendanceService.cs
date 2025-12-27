using EventEase.Models;

namespace EventEase.Services;

public class AttendanceService(LocalStorageService storage)
{
    private const string Key = "eventease_attendance";

    // Get all attendance records
    public async Task<List<AttendanceModel>> GetAllAsync()
    {
        var list = await storage.GetItemAsync<List<AttendanceModel>>(Key);
        return list ?? [];
    }

    // Get attendance for a specific event
    public async Task<List<AttendanceModel>> GetByEventAsync(int eventId)
    {
        var list = await GetAllAsync();
        return list.Where(a => a.EventId == eventId).ToList();
    }

    // Explicitly set presence for a registration
    public async Task SetPresenceAsync(Guid registrationId, int eventId, bool isPresent)
    {
        var list = await GetAllAsync();
        var record = list.FirstOrDefault(a => a.RegistrationId == registrationId);

        if (record == null)
        {
            record = new AttendanceModel
            {
                RegistrationId = registrationId,
                EventId = eventId,
                IsPresent = isPresent,
                CheckInTime = isPresent ? DateTime.Now : null
            };
            list.Add(record);
        }
        else
        {
            record.IsPresent = isPresent;
            record.CheckInTime = isPresent ? DateTime.Now : null;
        }

        await storage.SetItemAsync(Key, list);
    }

    // Toggle presence for a specific registration
    public async Task TogglePresenceAsync(Guid registrationId, int eventId)
    {
        var list = await GetAllAsync();
        
        var record = list.FirstOrDefault(a => a.RegistrationId == registrationId);

        if (record == null)
        {
            // If no record exists, create one as "Present"
            record = new AttendanceModel
            {
                RegistrationId = registrationId,
                EventId = eventId,
                IsPresent = true,
                CheckInTime = DateTime.Now
            };
            list.Add(record);
        }
        else
        {
            // Toggle state
            record.IsPresent = !record.IsPresent;
            record.CheckInTime = record.IsPresent ? DateTime.Now : null;
        }
        
        await storage.SetItemAsync(Key, list);
    }
}