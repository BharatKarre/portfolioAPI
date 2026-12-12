using Portfolio.Domain.Entities;

namespace Portfolio.Application.Interfaces;

public interface IProfileRepository : IRepository<Profile>
{
    Task<Profile?> GetProfileAsync();
}
