using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.DTOs;
using Portfolio.Application.Interfaces;
using Microsoft.AspNetCore.RateLimiting;

namespace Portfolio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IContactService _contactService;

    public ContactController(IContactService contactService)
    {
        _contactService = contactService;
    }

    [EnableRateLimiting("ContactPolicy")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] ContactMessageDto contactDto)
    {
        await _contactService.CreateContactMessageAsync(contactDto);

        return Ok(new
        {
            message = "Your message has been received successfully."
        });
    }
}
