using Portfolio.Application.DTOs;

namespace Portfolio.Application.Interfaces;

public interface IContactService
{
    Task CreateContactMessageAsync(ContactMessageDto contactDto);
}
