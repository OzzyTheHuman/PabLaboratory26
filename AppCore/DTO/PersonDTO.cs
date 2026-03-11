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
    
    // nie ma takich pol jak email np. mozna rozwazyc dodanie (tak jak jest nizej)
    public static PersonDTO FromEntity(Person person) => new()
    {
        Id =  person.Id,
        FirstName = person.FirstName,
        LastName = person.LastName,
        Position = person.Position,
        BirthDate = person.BirthDate,
        Gender = person.Gender,
        EmployerId = person.Employer?.Id,
    };
    
    // zeby dzialalo mapowanie employer to trzeba wziasc wiecej danych, moze z innego dto ?
    public static explicit operator Person(PersonDTO dto) => new()
    {
        FirstName = dto.FirstName,
        LastName = dto.LastName,
        Position = dto.Position,
        BirthDate = dto.BirthDate,
        Gender = dto.Gender,
    };
}







public record CreatePersonDto(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string? Position,
    DateTime? BirthDate,
    Gender Gender,
    Guid? EmployerId,
    AddressDto? Address
);

public record UpdatePersonDto(
    string? FirstName,
    string? LastName,
    string? Email,
    string? Phone,
    string? Position,
    DateTime? BirthDate,
    Gender? Gender,
    Guid? EmployerId,
    AddressDto? Address,
    ContactStatus? Status
);