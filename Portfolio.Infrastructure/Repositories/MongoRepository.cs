using MongoDB.Bson;
using MongoDB.Driver;
using Portfolio.Application.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Infrastructure.Data;

namespace Portfolio.Infrastructure.Repositories;

public class MongoRepository<T> : IRepository<T>
    where T : class, IEntity
{
    protected readonly IMongoCollection<T> Collection;

    public MongoRepository(MongoDbContext context)
    {
        Collection = context.GetCollection<T>(
            typeof(T).Name);
    }

    public async Task<T?> GetByIdAsync(string id)
    {
        return await Collection
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await Collection
            .Find(_ => true)
            .ToListAsync();
    }

    public async Task CreateAsync(T entity)
    {
        if (string.IsNullOrWhiteSpace(entity.Id))
        {
            entity.Id = ObjectId.GenerateNewId().ToString();
        }

        await Collection.InsertOneAsync(entity);
    }

    public async Task UpdateAsync(string id, T entity)
    {
        entity.Id = id;

        await Collection.ReplaceOneAsync(
            x => x.Id == id,
            entity);
    }

    public async Task DeleteAsync(string id)
    {
        await Collection.DeleteOneAsync(
            x => x.Id == id);
    }
}
