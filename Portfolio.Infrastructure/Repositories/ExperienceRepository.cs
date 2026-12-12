using MongoDB.Driver;
using Portfolio.Application.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Infrastructure.Data;

namespace Portfolio.Infrastructure.Repositories;

public class ExperienceRepository
    : MongoRepository<Experience>, IExperienceRepository
{
    public ExperienceRepository(MongoDbContext context)
        : base(context)
    {
    }

    public async Task<List<Experience>> GetAllExperiencesAsync()
    {
        return await Collection
            .Find(_ => true)
            .SortByDescending(x => x.StartDate)
            .ToListAsync();
    }
}
