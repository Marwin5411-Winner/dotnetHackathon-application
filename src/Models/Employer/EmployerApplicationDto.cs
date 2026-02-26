namespace Vocaiton.Models.Employer;

public class EmployerApplicationDto
{
    public string ApplicationId { get; set; } = "";
    public string Status { get; set; } = "Saved";
    public string? Notes { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string JobId { get; set; } = "";
    public string JobTitle { get; set; } = "";
    public string CandidateId { get; set; } = "";
    public string CandidateEmail { get; set; } = "";
}

public class EmployerApplicationsResponse
{
    public List<EmployerApplicationDto> Applications { get; set; } = [];
}

public class EmployerUpdateApplicationRequest
{
    public string? Status { get; set; }
    public string? Notes { get; set; }
}
