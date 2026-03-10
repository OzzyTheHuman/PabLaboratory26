using AppCore.Interfaces;
using AppCore.Models;

namespace Infrastructure.Memory;

public class MemoryPersonRepository : MemoryGenericRepository<Person>, IPersonRepositoryAsync
{
    public Task<IEnumerable<Person>> GetEmployeesByCompanyIdAsync(Guid companyId)
    {
        IEnumerable<Person> result = _data.Values
            .Where(person => person.Employer != null && person.Employer.Id == companyId)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<IEnumerable<Person>> GetMembersByOrganizationIdAsync(Guid organizationId)
    {
        IEnumerable<Person> result = _data.Values
            .Where(person => person.Organization != null && person.Organization.Id == organizationId)
            .ToList();

        return Task.FromResult(result);
    }
}