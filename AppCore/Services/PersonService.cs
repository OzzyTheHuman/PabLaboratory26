using AppCore.DTO;
using AppCore.Exceptions;
using AppCore.Interfaces;
using AppCore.Models;

namespace AppCore.Services;

public class PersonService(IContactUnitOfWork unitOfWork) : IPersonService
{
    public async Task<PagedResult<PersonDTO>> FindAllPeoplePaged(int page, int size)
    {
        var peoplePage = await unitOfWork.Persons.FindPagedAsync(page, size);
        var dtos = peoplePage.Items.Select(p => PersonDTO.FromEntity(p)).ToList();
        
        return new PagedResult<PersonDTO>(dtos, peoplePage.TotalCount, peoplePage.Page, peoplePage.PageSize);
    }

    public async Task<IEnumerable<PersonDTO>> FindPeopleFromCompany(Guid companyId)
    {
        var employees = await unitOfWork.Persons.GetEmployeesByCompanyIdAsync(companyId);
        var dtos = employees.Select(p => PersonDTO.FromEntity(p));
        
        return dtos;
    }

    public async Task<Person> AddPerson(PersonDTO personDto)
    {
        var newId = Guid.NewGuid();
        var personEntity = PersonDTO.ToEntity(personDto, newId);
        await unitOfWork.Persons.AddAsync(personEntity);
        await unitOfWork.SaveChangesAsync();
        
        return personEntity;
    }
    // Lab5.1 - nazywa się to w instrukcji GetPerson, bylo to implementowane pod inną nazwą w Lab4.3 (GetById)
    public async Task<PersonDTO?> GetPersonById(Guid personId)
    {
        var person = await unitOfWork.Persons.FindByIdAsync(personId);
        if (person == null)
            return null;
        return PersonDTO.FromEntity(person);
    }

    public async Task<Person> UpdatePerson(Guid id, UpdatePersonDTO personDto)
    {
        var entity = await unitOfWork.Persons.FindByIdAsync(id);

        if (entity == null)
        {
            throw new ContactNotFoundException($"Person with {id} ID doesnt exist.");
        }
        
        entity.FirstName = personDto.FirstName ?? entity.FirstName;
        entity.LastName = personDto.LastName ?? entity.LastName;
        entity.Email = personDto.Email ?? entity.Email;
        entity.Phone = personDto.Phone ?? entity.Phone;
        entity.Position = personDto.Position ?? entity.Position;
        entity.BirthDate = personDto.BirthDate ?? entity.BirthDate;
        entity.Gender = personDto.Gender ?? entity.Gender;
        entity.Status = personDto.Status ?? entity.Status;
        
        if (personDto.EmployerId.HasValue)
        {
            entity.Employer = new Company { Id = personDto.EmployerId.Value };
        }

        if (personDto.Address != null)
        {
            entity.Address = AddressDto.ToEntity(personDto.Address);
        }
        
        // ;)
        entity.UpdatedAt = DateTime.UtcNow;
        
        var person = await unitOfWork.Persons.UpdateAsync(entity);
        await unitOfWork.SaveChangesAsync();
        
        return person;
    }
    
    public async Task EditPersonProperties(PersonDTO personDto)
    {
        var personEntity = PersonDTO.ToEntity(personDto, personDto.Id);
        await unitOfWork.Persons.UpdateAsync(personEntity);
    }

    public async Task RemoveContact(Guid contactId)
    {
        await unitOfWork.Persons.RemoveById(contactId);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task AddNoteToContact(Guid contactId, Note note)
    {
        await unitOfWork.Contacts.AddNoteToContactAsync(contactId, note);
    }

    public async Task RemoveNoteFromContact(Guid contactId, Guid noteId)
    {
        var person = await unitOfWork.Persons.FindByIdAsync(contactId);

        if (person == null)
        {
            throw new ContactNotFoundException($"Person with {contactId} ID doesnt exist.");
        }

        if (person.Notes != null)
        {
            var noteToRemove = person.Notes.FirstOrDefault(n => n.Id == noteId);
            
            if (noteToRemove != null)
            {
                person.Notes.Remove(noteToRemove);

                await unitOfWork.Persons.UpdateAsync(person);
                await unitOfWork.SaveChangesAsync();
            }
            // jeśli noteToRemove jest null, to nic nie robimy
        }
    }

    public async Task AddTagToContactAsync(Guid contactId, Guid tagId)
    {
        await unitOfWork.Contacts.AddTagToContactAsync(contactId, tagId);
    }

    public async Task RemoveTagFromContactAsync(Guid contactId, Guid tagId)
    {
        await unitOfWork.Contacts.RemoveTagFromContactAsync(contactId, tagId);
    }

    public async Task<Note> AddNoteToPerson(Guid personId, CreateNoteDto noteDto)
    {
        var person = await unitOfWork.Persons.FindByIdAsync(personId);
        
        if (person == null)
        {
            throw new ContactNotFoundException($"Person with {personId} ID doesnt exist.");
        }

        var note = new Note
        {
            Id = Guid.NewGuid(),
            Content = noteDto.Content,
            CreatedBy = noteDto.CreatedBy,
            CreatedAt = DateTime.UtcNow
        };

        await unitOfWork.Contacts.AddNoteToContactAsync(personId, note);
        await unitOfWork.SaveChangesAsync();

        return note;
    }

    public Task<PersonDTO> GetPerson(Guid personId)
    {
        return GetPersonById(personId);
    }
}
