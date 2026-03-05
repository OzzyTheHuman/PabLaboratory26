using AppCore.Models;
using AppCore.Models.Enums;

namespace AppCore.Interfaces;

public interface IOrganizationRepositoryAsync : IGenericRepositoryAsync<Organization>
{
    Task<IEnumerable<Organization>> GetOrganizationsByTypeAsync(OrganizationType type);
    Task<IEnumerable<Person>> GetPeopleFromOrganizationByIdAsync(Guid organizationId);
}