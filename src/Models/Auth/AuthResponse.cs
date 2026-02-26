namespace Vocaiton.Models.Auth;

public class AuthResponse
{
    public string Token { get; set; } = "";
    public UserDto User { get; set; } = new();
}

public class UserDto
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsCandidate { get; set; }
    public bool IsEmployer { get; set; }
}
