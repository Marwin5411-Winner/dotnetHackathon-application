namespace Vocaiton.Models.Candidate;

public class OnboardingResponse
{
    public string ProfileId { get; set; } = "";
    public string? ResumeId { get; set; }
    public bool IsOnboardingComplete { get; set; }
}

public class ProfileUpdateResponse
{
    public string ProfileId { get; set; } = "";
}
