using MongoDB.Driver;
using Portfolio.Application.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Infrastructure.Data;

namespace Portfolio.Infrastructure.Repositories;

public class ProfileRepository
    : MongoRepository<Profile>, IProfileRepository
{
    public ProfileRepository(MongoDbContext context)
        : base(context)
    {
    }

    public async Task<Profile?> GetProfileAsync()
    {
        return await Collection
            .Find(_ => true)
            .FirstOrDefaultAsync();
    }
}
