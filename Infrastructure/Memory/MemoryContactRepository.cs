using AppCore.DTO;
using AppCore.Exceptions;
using AppCore.Interfaces;
using AppCore.Models;

namespace Infrastructure.Memory;

public class MemoryContactRepository : MemoryGenericRepository<Contact>, IContactRepositoryAsync
{
    public async Task<PagedResult<Contact>> SearchContactsAsync(ContactSearchDto searchDto)
    {
        IEnumerable<Contact> query = _data.Values;

        if (!string.IsNullOrWhiteSpace(searchDto.Query))
        {
            query = query.Where(c =>
                (c.Email != null && c.Email.Contains(searchDto.Query, StringComparison.OrdinalIgnoreCase)) ||
                (c.Phone != null && c.Phone.Contains(searchDto.Query, StringComparison.OrdinalIgnoreCase)) ||
                c.GetDisplayName().Contains(searchDto.Query, StringComparison.OrdinalIgnoreCase)
            );
        }

        if (searchDto.Status.HasValue)
        {
            query = query.Where(c => c.Status == searchDto.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchDto.Tag))
        {
            query = query.Where(c => 
                c.Tags != null && c.Tags.Any(t => 
                    t.Name != null && t.Name.Contains(searchDto.Tag, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(searchDto.ContactType))
        {
            query = query.Where(c => c.GetType().Name.Equals(searchDto.ContactType, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = query.Count();

        var items = query
            .Skip((searchDto.Page - 1) * searchDto.PageSize)
            .Take(searchDto.PageSize)
            .ToList();

        var result = new PagedResult<Contact>(items, totalCount, searchDto.Page, searchDto.PageSize);
        return await Task.FromResult(result);
    
    }

    public async Task<IEnumerable<Contact>> GetContactsByTagAsync(Guid tagId)
    {
        IEnumerable<Contact> result = _data.Values
            .Where(c => c.Tags != null && c.Tags.Any(t => t.Id == tagId))
            .ToList();

        return await Task.FromResult(result);
    }
    
    public async Task<IEnumerable<Note>> GetContactNotesAsync(Guid contactId)
    {
        if (_data.TryGetValue(contactId, out var contact))
        {
            IEnumerable<Note> result = contact.Notes ?? new List<Note>();
            return await Task.FromResult(result);
        }

        return await Task.FromResult<IEnumerable<Note>>(new List<Note>());
    }

    public Task AddNoteToContactAsync(Guid contactId, Note note)
    {
        if (_data.TryGetValue(contactId, out var contact))
        {
            if (contact.Notes == null)
            {
                contact.Notes = new List<Note>();
            }

            contact.Notes.Add(note);
        }
        else
        {
            throw new ContactNotFoundException($"Add note to the contact operation error. Contact with {contactId} ID wasnt found.");
            // throw new KeyNotFoundException($"Add note to contact operation error. Contact with {contactId} ID wasnt found.");
        }

        return Task.CompletedTask;
    }
    
    public Task RemoveNoteFromContactAsync(Guid contactId, Note note)
    {
        if (_data.TryGetValue(contactId, out var contact))
        {
            if (contact.Notes != null)
            {
                var noteToRemove = contact.Notes.FirstOrDefault(n => n.Id == note.Id);

                if (noteToRemove != null)
                {
                    contact.Notes.Remove(noteToRemove);
                }
            }
        }
        else
        {
            throw new ContactNotFoundException($"Remove note from the contact operation error. Contact with {contactId} ID wasnt found.");
            // throw new KeyNotFoundException($"Remove note from contact operation error. Contact with {contactId} ID wasnt found or note with {note.Id} ID wasnt found.");
        }

        return Task.CompletedTask;
    }
    
    public Task AddTagToContactAsync(Guid contactId, Guid tagId)
    {
        if (_data.TryGetValue(contactId, out var contact))
        {
            if (contact.Tags == null)
            {
                contact.Tags = new List<Tag>();
            }

            if (!contact.Tags.Any(t => t.Id == tagId))
            {
                contact.Tags.Add(new Tag { Id = tagId });
            }
        }
        else
        {
            throw new ContactNotFoundException($"Add tag from the contact operation error. Contact with {contactId} ID wasnt found.");
            // throw new KeyNotFoundException($"Add tag from contact operation error. Contact with {contactId} ID wasnt found or tag with {tagId} already exist.");
        }

        return Task.CompletedTask;
    }

    
    public Task RemoveTagFromContactAsync(Guid contactId, Guid tagId)
    {
        if (_data.TryGetValue(contactId, out var contact))
        {
            if (contact.Tags != null)
            {
                var tagToRemove = contact.Tags.FirstOrDefault(t => t.Id == tagId);

                if (tagToRemove != null)
                {
                    contact.Tags.Remove(tagToRemove);
                }
            }
        }
        else
        {
            throw new ContactNotFoundException($"Remove tag from the contact operation error. Contact with {contactId} ID wasnt found.");
            // throw new KeyNotFoundException($"Remove tag from contact operation error. Contact with {contactId} ID wasnt found or tag with {tagId} isnt bound.");
        }

        return Task.CompletedTask;
    }
}