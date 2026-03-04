using AppCore.ValueObjects;

namespace AppCore.Models;

public class AddressOld
{
    public required int Id { get; set; }
    public required string Street { get; set; }
    public required string City { get; set; }
    public required string ZipCode { get; set; }
    // do wyboru tylko rzeczy z enuma Country
    public required CountryOLD CountryOld { get; set; }
}