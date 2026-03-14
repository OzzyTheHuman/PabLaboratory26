using AppCore.Models;
using AppCore.Models.Enums;

namespace AppCore.DTO;

public record CreatePersonDTO(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string? Position,
    DateTime? BirthDate,
    Gender Gender,
    Guid? EmployerId,
    AddressDto? Address)
{
    // Formularz "DO ZAPISU" (Wejście do systemu). Nie ma identyfikatorów, bo to surowe dane od użytkownika

    public static Person ToEntity(CreatePersonDTO dto, Guid newId) => new()
    {
        Id = newId,
        CreatedAt = DateTime.UtcNow,
        Status = ContactStatus.Active,
        Email = dto.Email,
        Phone = dto.Phone,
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