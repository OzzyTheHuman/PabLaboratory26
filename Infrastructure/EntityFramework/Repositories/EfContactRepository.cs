using AppCore.DTO;
using AppCore.Exceptions;
using AppCore.Interfaces;
using AppCore.Models;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfContactRepository(ContactsDbContext context) :
    EfGenericRepository<Contact>(context.Contacts),
    IContactRepositoryAsync
{
    public async Task<PagedResult<Contact>> SearchContactsAsync(ContactSearchDto contactSearchDto)
    {
        // 1. Zaczynamy budować zapytanie do bazy (jeszcze go nie wykonujemy)
        var query = context.Contacts
            .Include(c => c.Tags)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(contactSearchDto.Query))
        {
            // Filtrujemy bezpośrednio po kolumnach.
            query = query.Where(c =>
                (c.Email != null && c.Email.Contains(contactSearchDto.Query)) ||
                (c.Phone != null && c.Phone.Contains(contactSearchDto.Query))
            );
        }

        if (contactSearchDto.Status.HasValue)
        {
            query = query.Where(c => c.Status == contactSearchDto.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(contactSearchDto.Tag))
        {
            query = query.Where(c => c.Tags != null && c.Tags.Any(t => t.Name.Contains(contactSearchDto.Tag)));
        }

        // Omijanie problemu ContactType. EF używa kolumny Discriminator ("ContactType")
        // automatycznie pod spodem, jeśli zapytasz o konkretny typ używając OfType<T>()
        if (!string.IsNullOrWhiteSpace(contactSearchDto.ContactType))
        {
            query = query.Where(c => EF.Property<string>(c, "ContactType") == contactSearchDto.ContactType);
        }

        var totalCount = await query.CountAsync(); // Zapytanie 1: COUNT(*) w SQL

        var items = await query
            .Skip((contactSearchDto.Page - 1) * contactSearchDto.PageSize)
            .Take(contactSearchDto.PageSize)
            .ToListAsync(); // Zapytanie 2: SELECT * ... OFFSET ... LIMIT

        return new PagedResult<Contact>(items, totalCount, contactSearchDto.Page, contactSearchDto.PageSize);
    }

    public async Task<IEnumerable<Contact>> GetContactsByTagAsync(Guid tagId)
    {
        return await context.Contacts
            .Include(c => c.Tags)
            .Where(c => c.Tags != null && c.Tags.Any(t => t.Id == tagId))
            .ToListAsync();
    }

    public async Task<IEnumerable<Note>> GetContactNotesAsync(Guid contactId)
    {
        var contact = await context.Contacts
            .Include(c => c.Notes)
            .FirstOrDefaultAsync(c => c.Id == contactId);

        if (contact == null)
            return new List<Note>();

        return contact.Notes;
    }

    public async Task AddNoteToContactAsync(Guid contactId, Note note)
    {
        var contact = await context.Contacts.FindAsync(contactId);
        if (contact == null)
            throw new ContactNotFoundException($"Contact with {contactId} ID wasnt found.");
        
        context.Entry(note).Property("ContactId").CurrentValue = contactId;
        await context.Set<Note>().AddAsync(note);
    }

    public async Task RemoveNoteFromContactAsync(Guid contactId, Note note)
    {
        var existingNote = await context.Set<Note>().FindAsync(note.Id);
        if (existingNote == null)
            throw new ContactNotFoundException($"Note not found.");
        
        context.Set<Note>().Remove(existingNote);
    }

    public async Task AddTagToContactAsync(Guid contactId, Guid tagId)
    {
        var contact = await context.Contacts
            .Include(c => c.Tags)
            .FirstOrDefaultAsync(c => c.Id == contactId);

        if (contact == null)
            throw new ContactNotFoundException($"Contact with {contactId} ID wasnt found.");

        // Przy relacji Wiele-do-Wielu (Contact <-> Tag) musimy też znaleźć istniejący Tag w bazie
        var tag = await context.Set<Tag>().FindAsync(tagId);
        if (tag == null)
            throw new Exception("Tag not found.");

        contact.Tags ??= new List<Tag>();
        
        if (!contact.Tags.Any(t => t.Id == tagId))
        {
            contact.Tags.Add(tag); // Powiązanie istniejącego Taga z kontaktem
        }
    }

    public async Task RemoveTagFromContactAsync(Guid contactId, Guid tagId)
    {
        var contact = await context.Contacts
            .Include(c => c.Tags)
            .FirstOrDefaultAsync(c => c.Id == contactId);

        if (contact == null)
            throw new ContactNotFoundException($"Contact not found.");

        var tagToRemove = contact.Tags?.FirstOrDefault(t => t.Id == tagId);
        if (tagToRemove != null)
        {
            contact.Tags!.Remove(tagToRemove); // Usunie tylko powiązanie w tabeli pośredniej
        }
    }
}