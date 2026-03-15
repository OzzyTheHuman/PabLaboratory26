using AppCore.Interfaces;
using AppCore.Models;
using AppCore.Models.Enums;

namespace Infrastructure.Memory;

public class MemoryOrganizationRepository : MemoryGenericRepository<Organization>, IOrganizationRepositoryAsync
{
    public async Task<IEnumerable<Organization>> GetOrganizationsByTypeAsync(OrganizationType type)
    {
        IEnumerable<Organization> result = _data.Values
            .Where(org => org.Type == type)
            .ToList();
        
        return await Task.FromResult(result);
    }

    public async Task<IEnumerable<Person>> GetPeopleFromOrganizationByIdAsync(Guid organizationId)
    {
        var organization = await FindByIdAsync(organizationId);

        if (organization == null)
        {
            return new List<Person>();
        }

        return organization.Members;
    }
}