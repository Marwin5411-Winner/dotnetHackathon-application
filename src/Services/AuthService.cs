using System.Text.Json;
using Vocaiton.Auth;
using Vocaiton.Models.Auth;

namespace Vocaiton.Services;

public class AuthService
{
    private readonly ApiClient _api;
    private readonly TokenStorageService _storage;
    private readonly JwtAuthStateProvider _authState;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AuthService(ApiClient api, TokenStorageService storage, JwtAuthStateProvider authState)
    {
        _api = api;
        _storage = storage;
        _authState = authState;
    }

    public async Task<AuthResponse> LoginAsync(string email, string password)
    {
        var result = await _api.LoginAsync(new LoginRequest { Email = email, Password = password });
        await StoreAuthData(result);
        return result;
    }

    public async Task<AuthResponse> RegisterAsync(string email, string password, string appMode)
    {
        var result = await _api.RegisterAsync(new RegisterRequest
        {
            Email = email,
            Password = password,
            AppMode = appMode
        });
        await StoreAuthData(result);
        return result;
    }

    public async Task LogoutAsync()
    {
        await _storage.ClearAllAsync();
        _authState.NotifyAuthStateChanged();
    }

    public async Task<UserDto?> GetStoredUserAsync()
    {
        var json = await _storage.GetUserDataAsync();
        if (string.IsNullOrEmpty(json)) return null;
        return JsonSerializer.Deserialize<UserDto>(json, JsonOptions);
    }

    private async Task StoreAuthData(AuthResponse result)
    {
        await _storage.SetTokenAsync(result.Token);
        await _storage.SetUserDataAsync(JsonSerializer.Serialize(result.User, JsonOptions));
        _authState.NotifyAuthStateChanged();
    }
}
