using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfPersonRepository(ContactsDbContext context) : EfGenericRepository<Person>(context.People), IPersonRepositoryAsync
{
    public async Task<IEnumerable<Person>> GetEmployeesByCompanyIdAsync(Guid companyId)
    {
        return await context.People
            // .AsNoTracking() // wyłącza system śledzenia zmian (Change Tracker) dla pozyskanych obiektów
            .Where(p => p.Employer != null && p.Employer.Id == companyId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Person>> GetMembersByOrganizationIdAsync(Guid organizationId)
    {
        return await context.People
            // .AsNoTracking()  // szybsze i lżejsze read-only, ale bedzie problem przy Update (nie zapisuje do czego updateowac)
            .Where(p => p.Organization != null && p.Organization.Id == organizationId)
            .ToListAsync();
    }
}