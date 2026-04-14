using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;
using Infrastructure.EntityFramework.Context;

namespace Infrastructure.EntityFramework.Repositories;

public class EfContactRepository(ContactsDbContext context) :
    EfGenericRepository<Contact>(context.Contacts),
    IContactRepositoryAsync
{
    public Task<Contact?> FindByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Contact>> FindAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<Contact>> FindPagedAsync(int page, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<Contact> AddAsync(Contact entity)
    {
        throw new NotImplementedException();
    }

    public Task<Contact> UpdateAsync(Contact entity)
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<Contact>> SearchContactsAsync(ContactSearchDto contactSearchDto)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Contact>> GetContactsByTagAsync(Guid tagId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Note>> GetContactNotesAsync(Guid contactId)
    {
        throw new NotImplementedException();
    }

    public Task AddNoteToContactAsync(Guid contactId, Note note)
    {
        throw new NotImplementedException();
    }

    public Task RemoveNoteFromContactAsync(Guid contactId, Note note)
    {
        throw new NotImplementedException();
    }

    public Task AddTagToContactAsync(Guid contactId, Guid tagId)
    {
        throw new NotImplementedException();
    }

    public Task RemoveTagFromContactAsync(Guid contactId, Guid tagId)
    {
        throw new NotImplementedException();
    }
}