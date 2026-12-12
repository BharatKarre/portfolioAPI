using Portfolio.Application.DTOs;
using Portfolio.Application.Interfaces;

namespace Portfolio.Application.Services;

public class SkillService : ISkillService
{
    private readonly ISkillRepository _skillRepository;

    public SkillService(ISkillRepository skillRepository)
    {
        _skillRepository = skillRepository;
    }

    public async Task<List<SkillDto>> GetActiveSkillsAsync()
    {
        var skills = await _skillRepository.GetActiveSkillsAsync();

        return skills.Select(skill => new SkillDto
        {
            Id = skill.Id,
            Name = skill.Name,
            Category = skill.Category,
            ProficiencyLevel = skill.ProficiencyLevel,
            DisplayOrder = skill.DisplayOrder
        }).ToList();
    }
}
