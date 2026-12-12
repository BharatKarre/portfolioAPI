namespace Portfolio.Domain.Entities;

public class Profile : IEntity
{
    public string Id { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string ProfessionalTitle { get; set; } = string.Empty;

    public string ShortIntroduction { get; set; } = string.Empty;

    public string About { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string GitHubUrl { get; set; } = string.Empty;

    public string LinkedInUrl { get; set; } = string.Empty;

    public string ResumeUrl { get; set; } = string.Empty;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
