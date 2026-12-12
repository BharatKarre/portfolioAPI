namespace Portfolio.Application.DTOs;

public class ProjectDto
{
    public string Id { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public List<string> Technologies { get; set; } = new();

    public string GitHubUrl { get; set; } = string.Empty;

    public string LiveDemoUrl { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public bool IsFeatured { get; set; }
}
