using AppCore.DTO;

namespace AppCore.Interfaces;

public interface IContactRepositoryAsync : IGenericRepositoryAsync<Contact>
{
    Task<IEnumerable<Contact>> SearchContactsFromDTOAsync(ContactSearchDto contactSearchDto, out PagedResult<Contact> contactSearchResult);
    Task<PagedResult<Contact>> SearchContactsFromDTOAsync(ContactSearchDto contactSearchDto);
    
    Task<IEnumerable<Contact>> GetContactsFromTagAsync(Guid tagId);
    Task<IEnumerable<Contact>> AddTagToContact(Guid companyId);
    
    Task<IEnumerable<Contact>> RemoveTagToContact(Guid companyId);
    Task<IEnumerable<Contact>> ReturnNotesFromContactByTag(Guid contactId);
    Task<IEnumerable<Contact>> ReturnContactNotesFromTag(Guid tagId);
}