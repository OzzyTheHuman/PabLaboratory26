using System.Security.Authentication;
using AppCore.Models;
using AppCore.Models.Enums;

namespace AppCore.DTO;

public record AddressDto(string Street, string City, string PostalCode, string Country, AddressType Type)
{
    public static AddressDto? FromEntity(Address? address)
    {
        if (address == null) return null;
        return new AddressDto(address.Street, 
            address.City, 
            address.PostalCode, 
            address.Country, 
            address.Type);
    }

    public static Address? ToEntity(AddressDto? dto)
    {
        if (dto == null) return null;
        return new Address
        {
            Street = dto.Street,
            City = dto.City,
            PostalCode = dto.PostalCode,
            Country = dto.Country,
            Type = dto.Type
        };
    }
}