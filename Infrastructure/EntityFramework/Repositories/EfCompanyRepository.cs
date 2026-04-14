using AppCore.Models;
using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;
using FluentValidation.Validators;
using Infrastructure.EntityFramework.Context;

namespace Infrastructure.EntityFramework.Repositories;

public class EfCompanyRepository(ContactsDbContext context) :
    EfGenericRepository<Company>(context.Companies),
    ICompanyRepositoryAsync
{
    public async Task<Company> GetByNipAsync(string nip)
    {
        return await GetCompanyByNIPAsync(nip);
    }

    public async Task<IEnumerable<Company>> SearchByNameAsync(string name)
    {
        return await GetCompaniesByNameAsync(name);
    }

    public async Task<IEnumerable<Person>> GetEmployeesAsync(Guid companyId)
    {
        return await GetCompanyEmployeesAsync(companyId);
    }

    public async Task<IEnumerable<Company>> GetCompaniesByNameAsync(string companyName)
    {
        IEnumerable<Company> result = context.Companies
            .Where(comp => comp.Name == companyName)
            .ToList();

        return await Task.FromResult(result);
    }

    public async Task<Company> GetCompanyByNIPAsync(string NIP)
    {
        var company = context.Companies.FirstOrDefault(c => c.NIP == NIP);

        return await Task.FromResult(company);
    }

    public async Task<IEnumerable<Person>> GetCompanyEmployeesAsync(Guid companyId)
    {
        var company = await FindByIdAsync(companyId);
        
        if (company == null)
        {
            return Enumerable.Empty<Person>();
        }

        return company.Employees;
    }
}