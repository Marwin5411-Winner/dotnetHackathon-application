using System.Net;
using System.Net.Http.Headers;
using Vocaiton.Services;

namespace Vocaiton.Auth;

public class AuthorizationMessageHandler : DelegatingHandler
{
    private readonly TokenStorageService _storage;

    public AuthorizationMessageHandler(TokenStorageService storage)
    {
        _storage = storage;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _storage.GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await _storage.ClearAllAsync();
        }

        return response;
    }
}
