using MongoDB.Driver;
using Portfolio.Application.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Infrastructure.Data;

namespace Portfolio.Infrastructure.Repositories;

public class ProjectRepository
    : MongoRepository<Project>, IProjectRepository
{
    public ProjectRepository(MongoDbContext context)
        : base(context)
    {
    }

    public async Task<List<Project>> GetFeaturedProjectsAsync()
    {
        return await Collection
            .Find(x => x.IsFeatured && x.IsActive)
            .SortBy(x => x.DisplayOrder)
            .ToListAsync();
    }
}
