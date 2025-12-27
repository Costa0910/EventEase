using Microsoft.JSInterop;

namespace EventEase.Services;

public class UserProfileService(LocalStorageService storage, StateContainer state, IJSRuntime js)
{
    private const string Key = "eventease_user_profile";
    
    
    // Get profile logic
    public async Task<UserProfileModel> GetProfileAsync()
    {
        var profile = await storage.GetItemAsync<UserProfileModel>(Key);

        if (profile is null)
        {
            // First-time load: default to system preference
            var prefersDark = await js.InvokeAsync<bool>("matchMedia", "(prefers-color-scheme: dark)");
            profile = new UserProfileModel { PreferredTheme = prefersDark ? "dark" : "light" };
        }
        else if (profile.PreferredTheme == "system")
        {
            var prefersDark = await js.InvokeAsync<bool>("matchMedia", "(prefers-color-scheme: dark)");
            profile.PreferredTheme = prefersDark ? "dark" : "light";
        }
        
        state.SetUserProfile(profile);
        await storage.SetItemAsync(Key, profile);
        return profile;
    }

    // Save profile logic
    public async Task SaveProfileAsync(UserProfileModel profile)
    {
        await storage.SetItemAsync(Key, profile);
        state.SetUserProfile(profile);
    }

    // Toggle bookmark logic
    public async Task ToggleSavedEventAsync(int eventId)
    {
        var profile = await GetProfileAsync();

        if (!profile.SavedEvents.Remove(eventId)) profile.SavedEvents.Add(eventId);

        await SaveProfileAsync(profile);
    }

    public async Task<bool> IsEventSavedAsync(int eventId)
    {
        var profile = await GetProfileAsync();
        return profile.SavedEvents.Contains(eventId);
    }
}