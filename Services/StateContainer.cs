namespace EventEase.Services;

public class StateContainer
{
    // The source of truth for the current UI session
    public UserProfileModel CurrentUserProfile { get; private set; } = new();

    // The event that components subscribe to
    public event Action OnChange = null!;

    public void SetUserProfile(UserProfileModel profile)
    {
        CurrentUserProfile = profile;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}