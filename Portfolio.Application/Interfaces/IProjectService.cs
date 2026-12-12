using Portfolio.Application.DTOs;

namespace Portfolio.Application.Interfaces;

public interface IProjectService
{
    Task<List<ProjectDto>> GetFeaturedProjectsAsync();
}
