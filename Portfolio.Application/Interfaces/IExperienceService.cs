using Portfolio.Application.DTOs;

namespace Portfolio.Application.Interfaces;

public interface IExperienceService
{
    Task<List<ExperienceDto>> GetAllExperiencesAsync();
}
