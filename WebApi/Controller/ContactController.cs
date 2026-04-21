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
    
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePerson(Guid id)
    {
        var dto = await service.GetPersonById(id);
        if (dto is null)
        {
            return NotFound();
        }
        
        await service.RemoveContact(id);
        return NoContent();
    }

    [HttpPost("{contactId:guid}/notes")]
    [ProducesResponseType(typeof(NoteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddNote([FromRoute] Guid contactId, [FromBody] CreateNoteDto dto)
    {
        var note = await service.AddNoteToPerson(contactId, dto);
        return CreatedAtAction(
            nameof(GetNotes),
            new { contactId },
            note);
    }

    [HttpDelete("{contactId:guid}/notes/{noteId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveNote([FromRoute] Guid contactId, [FromRoute] Guid noteId)
    {
        await service.RemoveNoteFromContact(contactId, noteId);
        // return NoContent(); <- to tez jest okej 
        return Ok(new { success = true, message = "Note removed." });
    }
    
    [HttpGet("{contactId:guid}/notes")]
    [ProducesResponseType(typeof(IEnumerable<NoteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetNotes([FromRoute] Guid contactId)
    {
        var person = await service.GetPerson(contactId);

        if (person == null)
        {
            return NotFound();
        }
        
        return Ok(person.Notes);
    }
}