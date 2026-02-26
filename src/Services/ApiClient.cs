using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.JSInterop;
using Vocaiton.Models.Auth;
using Vocaiton.Models.Candidate;
using Vocaiton.Models.Employer;

namespace Vocaiton.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;
    private readonly TokenStorageService _tokenStorage;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public ApiClient(HttpClient http, IJSRuntime js, TokenStorageService tokenStorage)
    {
        _http = http;
        _js = js;
        _tokenStorage = tokenStorage;
    }

    // Auth
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var response = await _http.PostAsJsonAsync("/api/auth/login", request, JsonOptions);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions))!;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var response = await _http.PostAsJsonAsync("/api/auth/register", request, JsonOptions);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions))!;
    }

    // Users
    public async Task<UserDto> SyncUserAsync()
    {
        var response = await _http.PostAsJsonAsync("/api/users/sync", new { }, JsonOptions);
        await EnsureSuccess(response);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        return JsonSerializer.Deserialize<UserDto>(result.GetProperty("user").GetRawText(), JsonOptions)!;
    }

    // Candidate - Resume
    public async Task<ResumeUploadResponse> UploadResumeAsync(Stream fileStream, string fileName, string contentType)
    {
        // Use JavaScript interop for file upload — Blazor WASM's HttpClient
        // mangles the multipart/form-data boundary when going through BrowserHttpHandler,
        // causing Cloudflare Workers to reject the request. Native fetch() + FormData works.
        using var ms = new MemoryStream();
        await fileStream.CopyToAsync(ms);
        var base64 = Convert.ToBase64String(ms.ToArray());

        var token = await _tokenStorage.GetTokenAsync() ?? "";
        var url = $"{_http.BaseAddress!.ToString().TrimEnd('/')}/api/candidate/resume";

        var json = await _js.InvokeAsync<string>("vocaitonUploadFile", url, token, base64, fileName, contentType);
        return JsonSerializer.Deserialize<ResumeUploadResponse>(json, JsonOptions)!;
    }

    // Candidate - Onboarding
    public async Task<OnboardingStatusResponse> GetCandidateOnboardingAsync()
    {
        var response = await _http.GetAsync("/api/candidate/onboarding");
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<OnboardingStatusResponse>(JsonOptions))!;
    }

    public async Task<OnboardingResponse> SubmitCandidateOnboardingAsync(OnboardingRequest request)
    {
        var response = await _http.PostAsJsonAsync("/api/candidate/onboarding", request, JsonOptions);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<OnboardingResponse>(JsonOptions))!;
    }

    // Candidate - Profile
    public async Task<ProfileUpdateResponse> UpdateCandidateProfileAsync(ProfileUpdateRequest request)
    {
        var response = await _http.PutAsJsonAsync("/api/candidate/profile", request, JsonOptions);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<ProfileUpdateResponse>(JsonOptions))!;
    }

    // Candidate - Matches
    public async Task<JobMatchesResponse> GetMatchesAsync(int limit = 50)
    {
        var response = await _http.GetAsync($"/api/candidate/matches?limit={limit}");
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<JobMatchesResponse>(JsonOptions))!;
    }

    // Candidate - Applications
    public async Task<ApplicationsResponse> GetCandidateApplicationsAsync()
    {
        var response = await _http.GetAsync("/api/candidate/applications");
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<ApplicationsResponse>(JsonOptions))!;
    }

    public async Task<CreateApplicationResponse> CreateApplicationAsync(CreateApplicationRequest request)
    {
        var response = await _http.PostAsJsonAsync("/api/candidate/applications", request, JsonOptions);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<CreateApplicationResponse>(JsonOptions))!;
    }

    public async Task UpdateApplicationAsync(string id, UpdateApplicationRequest request)
    {
        var response = await _http.PatchAsJsonAsync($"/api/candidate/applications/{id}", request, JsonOptions);
        await EnsureSuccess(response);
    }

    // Employer - Onboarding
    public async Task<CompanyOnboardingResponse> GetEmployerOnboardingAsync()
    {
        var response = await _http.GetAsync("/api/employer/onboarding");
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<CompanyOnboardingResponse>(JsonOptions))!;
    }

    public async Task<CompanyOnboardingResponse> SubmitEmployerOnboardingAsync(CompanyOnboardingRequest request)
    {
        var response = await _http.PostAsJsonAsync("/api/employer/onboarding", request, JsonOptions);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<CompanyOnboardingResponse>(JsonOptions))!;
    }

    // Employer - Company
    public async Task<CompanyResponse> GetCompanyAsync()
    {
        var response = await _http.GetAsync("/api/employer/company");
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<CompanyResponse>(JsonOptions))!;
    }

    // Employer - Jobs
    public async Task<CreateJobResponse> CreateJobAsync(CreateJobRequest request)
    {
        var response = await _http.PostAsJsonAsync("/api/employer/jobs", request, JsonOptions);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<CreateJobResponse>(JsonOptions))!;
    }

    public async Task<JobsResponse> GetJobsAsync()
    {
        var response = await _http.GetAsync("/api/employer/jobs");
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<JobsResponse>(JsonOptions))!;
    }

    // Employer - Applications
    public async Task<EmployerApplicationsResponse> GetEmployerApplicationsAsync()
    {
        var response = await _http.GetAsync("/api/employer/applications");
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<EmployerApplicationsResponse>(JsonOptions))!;
    }

    public async Task UpdateEmployerApplicationAsync(string id, EmployerUpdateApplicationRequest request)
    {
        var response = await _http.PatchAsJsonAsync($"/api/employer/applications/{id}", request, JsonOptions);
        await EnsureSuccess(response);
    }

    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new ApiException((int)response.StatusCode, body);
        }
    }
}

public class ApiException : Exception
{
    public int StatusCode { get; }
    public string ResponseBody { get; }

    public ApiException(int statusCode, string responseBody)
        : base($"API error {statusCode}: {responseBody}")
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }
}
