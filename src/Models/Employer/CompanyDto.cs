namespace Vocaiton.Models.Employer;

public class CompanyDto
{
    public string Id { get; set; } = "";
    public string OwnerId { get; set; } = "";
    public string CompanyName { get; set; } = "";
    public string? Description { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? Industry { get; set; }
    public string? LogoUrl { get; set; }
    public string? Size { get; set; }
    public bool IsOnboardingComplete { get; set; }
    public DateTime? CreatedAt { get; set; }
}

public class CompanyOnboardingResponse
{
    public bool IsOnboardingComplete { get; set; }
    public CompanyDto? Company { get; set; }
}

public class CompanyResponse
{
    public CompanyDto? Company { get; set; }
}
