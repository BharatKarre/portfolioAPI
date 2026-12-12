using Portfolio.Domain.Entities;

namespace Portfolio.Application.Interfaces;

public interface ISkillRepository : IRepository<Skill>
{
    Task<List<Skill>> GetActiveSkillsAsync();
}
