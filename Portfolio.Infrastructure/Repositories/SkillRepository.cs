using MongoDB.Driver;
using Portfolio.Application.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Infrastructure.Data;

namespace Portfolio.Infrastructure.Repositories;

public class SkillRepository
    : MongoRepository<Skill>, ISkillRepository
{
    public SkillRepository(MongoDbContext context)
        : base(context)
    {
    }

    public async Task<List<Skill>> GetActiveSkillsAsync()
    {
        return await Collection
            .Find(x => x.IsActive)
            .SortBy(x => x.DisplayOrder)
            .ToListAsync();
    }
}
