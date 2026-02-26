namespace Vocaiton.Services;

public class ThemeService
{
    private readonly TokenStorageService _storage;
    private bool _isDarkMode;

    public bool IsDarkMode => _isDarkMode;
    public event Action? OnChange;

    public ThemeService(TokenStorageService storage)
    {
        _storage = storage;
    }

    public async Task InitializeAsync()
    {
        _isDarkMode = await _storage.GetDarkModeAsync();
    }

    public async Task ToggleDarkModeAsync()
    {
        _isDarkMode = !_isDarkMode;
        await _storage.SetDarkModeAsync(_isDarkMode);
        OnChange?.Invoke();
    }
}
