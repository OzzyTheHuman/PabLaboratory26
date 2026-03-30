using AppCore.Models;

namespace AppCore.DTO;

public record NoteDto(Guid Id, string Content, DateTime CreatedAt, string CreatedBy)
{
    public static NoteDto? FromEntity(Note? note)
    {
        if  (note == null) return null;
        return new NoteDto(note.Id, note.Content, note.CreatedAt, note.CreatedBy);
    }

    public static Note? ToEntity(NoteDto? dto)
    {
        if (dto == null) return null;
        return new Note
        {
            Id = dto.Id,
            Content = dto.Content,
            CreatedAt = dto.CreatedAt,
            CreatedBy = dto.CreatedBy
        };
    }
}