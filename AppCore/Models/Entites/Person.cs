using AppCore.DTO;
using AppCore.Models.Enums;

namespace AppCore.Models;

public class Person : Contact
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? MiddleName { get; set; }
    public DateTime? BirthDate { get; set; }
    public Gender Gender { get; set; }
    public string? Position { get; set; }
    public Organization? Organization { get; set; }
    public Company? Employer { get; set; }
    
    public override string GetDisplayName() 
        => $"{FirstName} {LastName}".Trim();
}

public record UpdatePersonDTO(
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