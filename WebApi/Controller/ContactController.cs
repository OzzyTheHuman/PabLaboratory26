using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;

[ApiController]
[Route("/api/contacts")]
public class ContactsController(IPersonService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllPersons(int page = 1, int size = 10)
    {
        return Ok(await service.FindAllPeoplePaged(page, size));
    }
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetPerson(Guid id)
    {
        var dto = await service.GetPersonById(id);
        if (dto is null)
        {
            return NotFound();
        }
        return Ok(dto);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(PersonDTO dto)
    {
        var result = await service.AddPerson(dto);
        return CreatedAtAction(nameof(GetPerson), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> EditPerson(Guid id, UpdatePersonDTO incomingDto)
    {
        var dto = await service.GetPersonById(id);
        if (dto is null)
        {
            return NotFound();
        }
        
        var result = await service.UpdatePerson(id, incomingDto);
        return Ok(result);
    }
}