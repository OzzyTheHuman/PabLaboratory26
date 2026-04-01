using AppCore.Models;
using AppCore.Models.Enums;

namespace AppCore.DTO;

public abstract record ContactBaseDto
{
        public Guid Id { get; init; }
        public string Email { get; init; }
        public string Phone { get; init; }
        public AddressDto? Address { get; init; }
        public ContactStatus Status { get; init; }
        public List<string> Tags { get; init; } = new();
        public List<NoteDto> Notes { get; set; } = new();
        public DateTime CreatedAt { get; init; }
}

// Przeniesione ponizsze metody do innych klas, nie da sie utworzyc obiektu w klasie abstract !

/*

public static ContactBaseDto FromEntity(Contact contact) => new()
{
        Id = contact.Id,
        Status = contact.Status,
        Email = contact.Email,
        Phone = contact.Phone,
        Tags = contact.Tags.ConvertAll(new Converter<Tag, string>(TagToString)),
        Notes = contact.Notes.ConvertAll(NoteToString),
        CreatedAt = contact.CreatedAt,
};

// coś z personDTO i addressDTO
public static ContactBaseDto ToEntity(CreatePersonDto dto, Guid id) => new()
{
        Id = id,
        Email = dto.Email,
        Phone = dto.Phone,
        Address =
};

public static string TagToString(Tag tag)
{
        return $"{tag.Name};{tag.Color}";
}

public static string NoteToString(Note note)
{
        return $"{note.Content};{note.CreatedAt};{note.CreatedBy}";
}
*/