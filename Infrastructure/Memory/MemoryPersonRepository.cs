using AppCore.Interfaces;
using AppCore.Models;
using AppCore.Models.Enums;

namespace Infrastructure.Memory;

public class MemoryPersonRepository : MemoryGenericRepository<Person>, IPersonRepositoryAsync
{
    // dodano mniej wlasciwosci Person niz zakladam ze potrzeba
    public MemoryPersonRepository() : base()
    {
        _data.Add(Guid.NewGuid(), new Person()
        {
            FirstName = "Adam",
            LastName = "Nowak",
            Gender = Gender.Male,
        });
        _data.Add(Guid.NewGuid(), new Person()
        {
            FirstName = "Ewa",
            LastName = "Nowak",
            Gender = Gender.Female,
        });
        _data.Add(Guid.NewGuid(), new Person()
        {
            FirstName = "Olu",
            LastName = "Nowak",
            Gender = Gender.NotSpecified,
        });
    }
    
    public async Task<IEnumerable<Person>> GetEmployeesByCompanyIdAsync(Guid companyId)
    {
        IEnumerable<Person> result = _data.Values
            .Where(person => person.Employer != null && person.Employer.Id == companyId);

        return await Task.FromResult(result);
    }

    public async Task<IEnumerable<Person>> GetMembersByOrganizationIdAsync(Guid organizationId)
    {
        IEnumerable<Person> result = _data.Values
            .Where(person => person.Organization != null && person.Organization.Id == organizationId);

        return await Task.FromResult(result);
    }

    public Task RemoveByIdAsync(Guid id)
    {
        _data.Remove(id);
        
        return Task.CompletedTask;
    }
    
    public async Task<IEnumerable<Person>> SearchAsync(string query)
    {
        IEnumerable<Person> result = _data.Values.Where(person => person.FirstName == query ||
                                                                  person.LastName == query ||
                                                                  person.Gender.ToString() == query ||
                                                                  person.MiddleName == query ||
                                                                  person.Position == query ||
                                                                  person.Email == query ||
                                                                  person.Phone == query ||
                                                                  person.Employer.Name == query ||
                                                                  person.Employer.Industry == query || 
                                                                  person.Organization.Name == query ||
                                                                  person.Address.City == query ||
                                                                  person.Address.Country == query ||
                                                                  person.Address.PostalCode == query ||
                                                                  person.Address.Street == query);
        return await Task.FromResult(result);
    }
}