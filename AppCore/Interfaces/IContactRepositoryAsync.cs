using AppCore.DTO;
using AppCore.Models;

namespace AppCore.Interfaces;

public interface IContactRepositoryAsync : IGenericRepositoryAsync<Contact>
{
    Task<PagedResult<Contact>> SearchContactsAsync(ContactSearchDto contactSearchDto);
    Task<IEnumerable<Contact>> GetContactsByTagAsync(Guid tagId);
    Task AddNoteToContactAsync(Guid contactId, Note note);
    Task<IEnumerable<Note>> GetContactNotesAsync(Guid contactId);
    Task AddTagToContactAsync(Guid contactId, Guid tagId);
    Task RemoveTagFromContactAsync(Guid contactId, Guid tagId);
}