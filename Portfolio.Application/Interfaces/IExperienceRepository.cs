using Portfolio.Domain.Entities;

namespace Portfolio.Application.Interfaces;

public interface IExperienceRepository : IRepository<Experience>
{
    Task<List<Experience>> GetAllExperiencesAsync();
}
