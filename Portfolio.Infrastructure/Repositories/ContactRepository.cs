using Portfolio.Application.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Infrastructure.Data;

namespace Portfolio.Infrastructure.Repositories;

public class ContactRepository
    : MongoRepository<ContactMessage>, IContactRepository
{
    public ContactRepository(MongoDbContext context)
        : base(context)
    {
    }
}
