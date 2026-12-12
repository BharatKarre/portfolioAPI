using Portfolio.Application.DTOs;

namespace Portfolio.Application.Interfaces;

public interface ISkillService
{
    Task<List<SkillDto>> GetActiveSkillsAsync();
}
