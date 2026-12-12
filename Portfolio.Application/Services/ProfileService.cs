using Portfolio.Application.DTOs;
using Portfolio.Application.Interfaces;

namespace Portfolio.Application.Services;

public class ProfileService : IProfileService
{
    private readonly IProfileRepository _profileRepository;

    public ProfileService(IProfileRepository profileRepository)
    {
        _profileRepository = profileRepository;
    }

    public async Task<ProfileDto?> GetProfileAsync()
    {
        var profile = await _profileRepository.GetProfileAsync();

        if (profile is null)
            return null;

        return new ProfileDto
        {
            FullName = profile.FullName,
            ProfessionalTitle = profile.ProfessionalTitle,
            ShortIntroduction = profile.ShortIntroduction,
            About = profile.About,
            Email = profile.Email,
            Location = profile.Location,
            GitHubUrl = profile.GitHubUrl,
            LinkedInUrl = profile.LinkedInUrl,
            ResumeUrl = profile.ResumeUrl
        };
    }
}
