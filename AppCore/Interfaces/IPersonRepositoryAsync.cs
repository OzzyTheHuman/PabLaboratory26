using AppCore.Models;

namespace AppCore.Interfaces;

public interface IPersonRepositoryAsync : IGenericRepositoryAsync<Person>
{
    Task<IEnumerable<Person>> GetEmployeesByCompanyIdAsync(Guid companyId);
    
    Task<IEnumerable<Person>> GetEmployeesAsync(Guid organizationId);
}