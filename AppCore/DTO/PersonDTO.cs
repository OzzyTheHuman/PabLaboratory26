using AppCore.Models;
using AppCore.Models.Enums;

namespace AppCore.DTO;

public record PersonDTO : ContactBaseDto
{
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public string? Position { get; init; }
    public DateTime? BirthDate { get; init; }
    public Gender Gender { get; init; }
    public Guid? EmployerId { get; init; }
    
    // Formularz "DO CZYTANIA" (Wyjście z systemu)
    public static PersonDTO FromEntity(Person person) => new()
    {
        Id = person.Id,
        Email = person.Email,
        Phone = person.Phone,
        Status = person.Status,
        CreatedAt = person.CreatedAt,
        Address = AddressDto.FromEntity(person.Address),
        Tags = person.Tags?.Select(t => $"{t.Name};{t.Color}").ToList() ?? new List<string>(),
        Notes = person.Notes?.Select(n => $"{n.Content} ; {n.CreatedAt} ; {n.CreatedBy} ; {n.Id}").ToList() ?? new List<string>(),
        FirstName = person.FirstName,
        LastName = person.LastName,
        Position = person.Position,
        BirthDate = person.BirthDate,
        Gender = person.Gender,
        EmployerId = person.Employer?.Id
    };
    
    // Formularz "DO ZAPISU" (Wejście do systemu)
    public static Person ToEntity(PersonDTO dto, Guid id) => new Person()
    {
        Id = id,
        Email = dto.Email,
        Phone = dto.Phone,
        Status = dto.Status,
        CreatedAt = dto.CreatedAt == default ? DateTime.UtcNow : dto.CreatedAt,
        Address = AddressDto.ToEntity(dto.Address),
        FirstName = dto.FirstName,
        LastName = dto.LastName,
        Position = dto.Position,
        BirthDate = dto.BirthDate,
        Gender = dto.Gender,
        Employer = dto.EmployerId.HasValue
            ? new Company { Id = dto.EmployerId.Value }
            : null
    };
}