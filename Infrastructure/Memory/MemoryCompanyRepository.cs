using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;

namespace Infrastructure.Memory;

public class MemoryCompanyRepository : MemoryGenericRepository<Company>, ICompanyRepositoryAsync
{
    public async Task<IEnumerable<Company>> GetCompaniesByNameAsync(string companyName)
    {
        IEnumerable<Company> result = _data.Values
            .Where(comp => comp.Name == companyName)
            .ToList();

        return await Task.FromResult(result);
    }

    public async Task<Company> GetCompanyByNIPAsync(string NIP)
    {
        var company = _data.Values.FirstOrDefault(c => c.NIP == NIP);

        return await Task.FromResult(company);
    }

    public async Task<IEnumerable<Person>> GetCompanyEmployeesAsync(Guid companyId)
    {
        var company = await FindByIdAsync(companyId);

        if (company == null)
        {
            return new List<Person>();
        }

        return company.Employees;
    }
}