using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Vocaiton.Services;

namespace Vocaiton.Auth;

public class JwtAuthStateProvider : AuthenticationStateProvider
{
    private readonly TokenStorageService _storage;
    private static readonly AuthenticationState Anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

    public JwtAuthStateProvider(TokenStorageService storage)
    {
        _storage = storage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _storage.GetTokenAsync();
        if (string.IsNullOrEmpty(token))
            return Anonymous;

        var claims = ParseClaimsFromJwt(token);
        if (claims == null)
            return Anonymous;

        // Check expiration
        var expClaim = claims.FindFirst("exp");
        if (expClaim != null && long.TryParse(expClaim.Value, out var exp))
        {
            var expDate = DateTimeOffset.FromUnixTimeSeconds(exp);
            if (expDate < DateTimeOffset.UtcNow)
            {
                await _storage.ClearAllAsync();
                return Anonymous;
            }
        }

        return new AuthenticationState(new ClaimsPrincipal(claims));
    }

    public void NotifyAuthStateChanged()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    private static ClaimsIdentity? ParseClaimsFromJwt(string jwt)
    {
        try
        {
            var parts = jwt.Split('.');
            if (parts.Length != 3) return null;

            var payload = parts[1];
            // Fix base64url padding
            payload = payload.Replace('-', '+').Replace('_', '/');
            switch (payload.Length % 4)
            {
                case 2: payload += "=="; break;
                case 3: payload += "="; break;
            }

            var bytes = Convert.FromBase64String(payload);
            var json = System.Text.Encoding.UTF8.GetString(bytes);
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var claims = new List<Claim>();

            if (root.TryGetProperty("userId", out var userId))
                claims.Add(new Claim(ClaimTypes.NameIdentifier, userId.GetString()!));

            if (root.TryGetProperty("email", out var email))
            {
                claims.Add(new Claim(ClaimTypes.Email, email.GetString()!));
                claims.Add(new Claim(ClaimTypes.Name, email.GetString()!));
            }

            if (root.TryGetProperty("isCandidate", out var isCand) && isCand.GetBoolean())
                claims.Add(new Claim("isCandidate", "true"));

            if (root.TryGetProperty("isEmployer", out var isEmp) && isEmp.GetBoolean())
                claims.Add(new Claim("isEmployer", "true"));

            if (root.TryGetProperty("exp", out var exp))
                claims.Add(new Claim("exp", exp.GetInt64().ToString()));

            return new ClaimsIdentity(claims, "jwt");
        }
        catch
        {
            return null;
        }
    }
}
