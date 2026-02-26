namespace Vocaiton.Models.Candidate;

public class ApplicationDto
{
    public string Id { get; set; } = "";
    public string Status { get; set; } = "Saved";
    public string? Notes { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string JobId { get; set; } = "";
    public string JobTitle { get; set; } = "";
    public string? JobApplyLink { get; set; }
}

public class ApplicationsResponse
{
    public List<ApplicationDto> Applications { get; set; } = [];
}

public class CreateApplicationRequest
{
    public string JobId { get; set; } = "";
    public string? Status { get; set; }
    public string? Notes { get; set; }
}

public class UpdateApplicationRequest
{
    public string? Status { get; set; }
    public string? Notes { get; set; }
}

public class CreateApplicationResponse
{
    public string ApplicationId { get; set; } = "";
}
