using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;
using AppCore.Models.Enums;
using Infrastructure.EntityFramework.Context;

namespace Infrastructure.EntityFramework.Repositories;

public class EfOrganizationRepository(ContactsDbContext context) :
    EfGenericRepository<Organization>(context.Organizations),
    IOrganizationRepositoryAsync
{
    public Task<Organization?> FindByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Organization>> FindAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<Organization>> FindPagedAsync(int page, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<Organization> AddAsync(Organization entity)
    {
        throw new NotImplementedException();
    }

    public Task<Organization> UpdateAsync(Organization entity)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Organization>> GetOrganizationsByTypeAsync(OrganizationType type)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Person>> GetPeopleFromOrganizationByIdAsync(Guid organizationId)
    {
        throw new NotImplementedException();
    }
}