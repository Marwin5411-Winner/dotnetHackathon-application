using System.ComponentModel.DataAnnotations;

namespace Vocaiton.Models.Employer;

public class CompanyOnboardingRequest
{
    [Required]
    public string CompanyName { get; set; } = "";
    public string? Description { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? Industry { get; set; }
    public string? LogoUrl { get; set; }
    public string? Size { get; set; }
}
