namespace Vocaiton.Models.Candidate;

public class JobMatchDto
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string? ApplyLink { get; set; }
    public string SourceType { get; set; } = "";
    public string? ExternalCompanyName { get; set; }
    public string? CompanyId { get; set; }
    public double Distance { get; set; }
    public double Similarity { get; set; }
    public string? MatchReason { get; set; }
}

public class JobMatchesResponse
{
    public List<JobMatchDto> Matches { get; set; } = [];
}
