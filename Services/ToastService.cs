namespace EventEase.Services;

public enum ToastLevel { Info, Success, Warning, Error }

public record ToastMessage(ToastLevel Level, string Title, string? Message = null, TimeSpan? Duration = null);

public class ToastService
{
    public event Action<ToastMessage>? OnShow;
    public event Action? OnClear;

    public void ShowInfo(string title, string? message = null, TimeSpan? duration = null) =>
        Show(new ToastMessage(ToastLevel.Info, title, message, duration));

    public void ShowSuccess(string title, string? message = null, TimeSpan? duration = null) =>
        Show(new ToastMessage(ToastLevel.Success, title, message, duration));

    public void ShowWarning(string title, string? message = null, TimeSpan? duration = null) =>
        Show(new ToastMessage(ToastLevel.Warning, title, message, duration));

    public void ShowError(string title, string? message = null, TimeSpan? duration = null) =>
        Show(new ToastMessage(ToastLevel.Error, title, message, duration));

    public void Clear() => OnClear?.Invoke();

    private void Show(ToastMessage toast) => OnShow?.Invoke(toast);
}

