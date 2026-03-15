using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;

namespace Infrastructure.Memory;

public class MemoryPersonService(IContactUnitOfWork unitOfWork) : IPersonService
{
    public async Task<PagedResult<PersonDTO>> FindAllPeoplePaged(int page, int size)
    {
        var peoplePage = await unitOfWork.Persons.FindPagedAsync(page, size);
        
        var dtos = peoplePage.Items.Select(p => PersonDTO.FromEntity(p)).ToList();
       
        return new PagedResult<PersonDTO>(dtos, peoplePage.TotalCount, peoplePage.Page, peoplePage.PageSize);
    }

    public async Task<IEnumerable<PersonDTO>> FindPeopleFromCompany(Guid companyId)
    {
        var empolyees = await unitOfWork.Persons.GetEmployeesByCompanyIdAsync(companyId);
        
        var dtos = empolyees.Select(p => PersonDTO.FromEntity(p));
        
        return dtos;
    }

    public async Task CreatePersonFromDto(PersonDTO personDto)
    {
        var newId = Guid.NewGuid();

        var personEntity = PersonDTO.ToEntity(personDto, newId);

        await unitOfWork.Persons.AddAsync(personEntity);

        await unitOfWork.SaveChangesAsync();
    }

    public async Task EditPersonProperties(PersonDTO personDto)
    {
        var personEntity = PersonDTO.ToEntity(personDto, personDto.Id);
        
        await unitOfWork.Persons.UpdateAsync(personEntity);
    }

    public async Task RemoveContact(Guid contactId)
    {
        await unitOfWork.Persons.RemoveById(contactId);
    }

    public async Task AddNoteToContact(Guid contactId, Note note)
    {
        await unitOfWork.Contacts.AddNoteToContactAsync(contactId, note);
    }

    public async Task RemoveNoteFromContact(Guid contactId, Note note)
    {
        await unitOfWork.Contacts.RemoveNoteFromContactAsync(contactId, note);
    }

    public async Task AddTagToContactAsync(Guid contactId, Guid tagId)
    {
        await unitOfWork.Contacts.AddTagToContactAsync(contactId, tagId);
    }

    public async Task RemoveTagFromContactAsync(Guid contactId, Guid tagId)
    {
        await unitOfWork.Contacts.RemoveTagFromContactAsync(contactId, tagId);
    }
}