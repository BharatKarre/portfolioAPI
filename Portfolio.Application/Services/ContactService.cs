using Portfolio.Application.DTOs;
using Portfolio.Application.Interfaces;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository _contactRepository;

    public ContactService(IContactRepository contactRepository)
    {
        _contactRepository = contactRepository;
    }

    public async Task CreateContactMessageAsync(
        ContactMessageDto contactDto)
    {
        var contactMessage = new ContactMessage
        {
            Name = contactDto.Name,
            Email = contactDto.Email,
            Subject = contactDto.Subject,
            Message = contactDto.Message,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        };

        await _contactRepository.CreateAsync(contactMessage);
    }
}
