namespace Vocaiton.Models.Candidate;

public class ProfileUpdateRequest
{
    public string[]? Passions { get; set; }
    public string[]? SoftSkills { get; set; }
    public int? CollaborationScore { get; set; }
    public int? StructureScore { get; set; }
    public int? RiskScore { get; set; }
    public string? TargetRole { get; set; }
    public string[]? TargetIndustries { get; set; }
    public string? CompanySize { get; set; }
    public string? WorkType { get; set; }
    public string? Location { get; set; }
    public bool? OpenToRelocation { get; set; }
    public string? ExpectedSalary { get; set; }
    public string[]? Languages { get; set; }
}
