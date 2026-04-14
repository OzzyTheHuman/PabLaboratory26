using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;
using Infrastructure.EntityFramework.Context;

namespace Infrastructure.EntityFramework.Repositories;

public class EfPersonRepository(ContactsDbContext context) :
    EfGenericRepository<Person>(context.People),
    IPersonRepositoryAsync
{
    public Task<Person?> FindByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Person>> FindAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<Person>> FindPagedAsync(int page, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<Person> AddAsync(Person entity)
    {
        throw new NotImplementedException();
    }

    public Task<Person> UpdateAsync(Person entity)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Person>> GetEmployeesByCompanyIdAsync(Guid companyId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Person>> GetMembersByOrganizationIdAsync(Guid organizationId)
    {
        throw new NotImplementedException();
    }
}