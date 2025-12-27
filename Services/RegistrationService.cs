using EventEase.Models;

namespace EventEase.Services;

public class RegistrationService(LocalStorageService storage, UserProfileService profileService)
{
    private const string Key = "eventease_registrations";

    // Get all registrations (READ)
    public async Task<List<RegistrationModel>> GetRegistrationsAsync()
    {
        var registrations = await storage.GetItemAsync<List<RegistrationModel>>(Key);

        return registrations ?? [];
    }

    // Get registrations for a specific event (FILTER)
    public async Task<List<RegistrationModel>> GetRegistrationsByEventAsync(int eventId)
    {
        var all = await GetRegistrationsAsync();
        return all.Where(r => r.EventId == eventId).ToList();
    }

    // Create a new registration (WRITE)
    public async Task CreateAsync(RegistrationModel registration)
    {
        // Ensure ID and Timestamp are set
        if (registration.RegistrationId == Guid.Empty) registration.RegistrationId = Guid.NewGuid();
        registration.Timestamp = DateTime.Now;

        var currentList = await GetRegistrationsAsync();

        currentList.Add(registration);
        await storage.SetItemAsync(Key, currentList);
        
        var profile = await profileService.GetProfileAsync();
        
        if (!profile.RegistrationHistory.Contains(registration.RegistrationId))
        {
            profile.RegistrationHistory.Add(registration.RegistrationId);
            
            if (string.IsNullOrEmpty(profile.Email))
            {
                profile.FullName = registration.FullName;
                profile.Email = registration.Email;
            }

            await profileService.SaveProfileAsync(profile);
        }

        //TODO Note: Logic to initialize an empty AttendanceModel entry could also happen here,
        // or purely within the AttendanceService when it scans registrations.
    }

    // Delete a registration (DELETE)
    public async Task DeleteAsync(Guid registrationId)
    {
        var currentList = await GetRegistrationsAsync();
        var registrationToRemove = currentList.FirstOrDefault(r => r.RegistrationId == registrationId);
        if (registrationToRemove != null) currentList.Remove(registrationToRemove);

        await storage.SetItemAsync(Key, currentList);
    }
}