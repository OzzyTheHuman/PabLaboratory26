using AppCore.Models;

namespace AppCore.Interfaces;

public interface ICompanyRepositoryAsync : IGenericRepositoryAsync<Company>
{
    Task<IEnumerable<Company>> GetCompaniesByNameAsync(string companyName);
    Task<Company> GetCompanyByNIPAsync(string NIP);
    Task<IEnumerable<Person>> GetCompanyEmployeesAsync(Guid companyId);
}