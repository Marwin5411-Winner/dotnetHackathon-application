using System.Text.Json;

namespace Vocaiton.Models.Candidate;

public class ResumeUploadResponse
{
    public string ResumeId { get; set; } = "";
    public JsonElement? ParsedData { get; set; }
    public bool HasEmbedding { get; set; }
}
