public class UserProfileModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PreferredTheme { get; set; } = "dark";
    public List<int> SavedEvents { get; set; } = [];
    public List<Guid> RegistrationHistory { get; set; } = [];
}