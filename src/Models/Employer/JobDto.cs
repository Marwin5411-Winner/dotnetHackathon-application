using System.ComponentModel.DataAnnotations;

namespace Vocaiton.Models.Employer;

public class CreateJobRequest
{
    [Required]
    public string Title { get; set; } = "";

    [Required]
    public string Description { get; set; } = "";

    public string? ApplyLink { get; set; }
}

public class JobDto
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string? ApplyLink { get; set; }
    public string Status { get; set; } = "open";
    public DateTime? CreatedAt { get; set; }
}

public class CreateJobResponse
{
    public string JobId { get; set; } = "";
}

public class JobsResponse
{
    public List<JobDto> Jobs { get; set; } = [];
}
