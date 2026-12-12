using Portfolio.Domain.Entities;

namespace Portfolio.Application.Interfaces;

public interface IProjectRepository : IRepository<Project>
{
    Task<List<Project>> GetFeaturedProjectsAsync();
}
