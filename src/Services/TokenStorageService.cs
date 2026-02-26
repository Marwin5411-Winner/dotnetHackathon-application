using Microsoft.JSInterop;

namespace Vocaiton.Services;

public class TokenStorageService
{
    private readonly IJSRuntime _js;

    private const string TokenKey = "vocaiton_token";
    private const string UserKey = "vocaiton_user";
    private const string ThemeKey = "vocaiton_theme";

    public TokenStorageService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<string?> GetTokenAsync()
        => await _js.InvokeAsync<string?>("localStorage.getItem", TokenKey);

    public async Task SetTokenAsync(string token)
        => await _js.InvokeVoidAsync("localStorage.setItem", TokenKey, token);

    public async Task RemoveTokenAsync()
        => await _js.InvokeVoidAsync("localStorage.removeItem", TokenKey);

    public async Task<string?> GetUserDataAsync()
        => await _js.InvokeAsync<string?>("localStorage.getItem", UserKey);

    public async Task SetUserDataAsync(string userData)
        => await _js.InvokeVoidAsync("localStorage.setItem", UserKey, userData);

    public async Task RemoveUserDataAsync()
        => await _js.InvokeVoidAsync("localStorage.removeItem", UserKey);

    public async Task<bool> GetDarkModeAsync()
    {
        var val = await _js.InvokeAsync<string?>("localStorage.getItem", ThemeKey);
        return val == "dark";
    }

    public async Task SetDarkModeAsync(bool isDark)
        => await _js.InvokeVoidAsync("localStorage.setItem", ThemeKey, isDark ? "dark" : "light");

    public async Task ClearAllAsync()
    {
        await RemoveTokenAsync();
        await RemoveUserDataAsync();
    }
}
