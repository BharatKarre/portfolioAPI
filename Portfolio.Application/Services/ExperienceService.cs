using Portfolio.Application.DTOs;
using Portfolio.Application.Interfaces;

namespace Portfolio.Application.Services;

public class ExperienceService : IExperienceService
{
    private readonly IExperienceRepository _experienceRepository;

    public ExperienceService(
        IExperienceRepository experienceRepository)
    {
        _experienceRepository = experienceRepository;
    }

    public async Task<List<ExperienceDto>> GetAllExperiencesAsync()
    {
        var experiences =
            await _experienceRepository.GetAllExperiencesAsync();

        return experiences.Select(experience => new ExperienceDto
        {
            Id = experience.Id,
            CompanyName = experience.CompanyName,
            JobTitle = experience.JobTitle,
            EmploymentType = experience.EmploymentType,
            Location = experience.Location,
            Description = experience.Description,
            Responsibilities = experience.Responsibilities,
            StartDate = experience.StartDate,
            EndDate = experience.EndDate,
            IsCurrentRole = experience.IsCurrentRole
        }).ToList();
    }
}
