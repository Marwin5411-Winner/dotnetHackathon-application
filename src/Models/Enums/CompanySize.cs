namespace Vocaiton.Models.Enums;

public static class CompanySize
{
    public const string Tiny = "1-10";
    public const string Small = "11-50";
    public const string Medium = "51-200";
    public const string Large = "201-500";
    public const string Enterprise = "500+";

    public static readonly string[] All = [Tiny, Small, Medium, Large, Enterprise];
}
