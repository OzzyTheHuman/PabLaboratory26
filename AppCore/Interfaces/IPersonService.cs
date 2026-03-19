using AppCore.DTO;
using AppCore.Models;

namespace AppCore.Interfaces;

public interface IPersonService
{
    Task<PagedResult<PersonDTO>> FindAllPeoplePaged(int page, int size);
    Task<IEnumerable<PersonDTO>> FindPeopleFromCompany(Guid companyId);
    Task<Person> AddPerson(PersonDTO personDto);
    Task<Person> UpdatePerson(Guid id, UpdatePersonDTO personDto);
    Task<PersonDTO?> GetById(Guid personId);
    Task EditPersonProperties(PersonDTO personDto);
    Task RemoveContact(Guid contactId);
    Task AddNoteToContact(Guid contactId, Note note);
    Task RemoveNoteFromContact(Guid contactId, Note note);
    Task AddTagToContactAsync(Guid contactId, Guid tagId);
    Task RemoveTagFromContactAsync(Guid contactId, Guid tagId);
}