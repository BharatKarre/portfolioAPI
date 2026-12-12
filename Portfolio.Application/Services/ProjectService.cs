using Portfolio.Application.DTOs;
using Portfolio.Application.Interfaces;

namespace Portfolio.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<List<ProjectDto>> GetFeaturedProjectsAsync()
    {
        var projects =
            await _projectRepository.GetFeaturedProjectsAsync();

        return projects.Select(project => new ProjectDto
        {
            Id = project.Id,
            Title = project.Title,
            Description = project.Description,
            Technologies = project.Technologies,
            GitHubUrl = project.GitHubUrl,
            LiveDemoUrl = project.LiveDemoUrl,
            ImageUrl = project.ImageUrl,
            IsFeatured = project.IsFeatured
        }).ToList();
    }
}
