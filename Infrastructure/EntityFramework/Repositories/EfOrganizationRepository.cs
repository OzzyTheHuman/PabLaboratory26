using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;
using AppCore.Models.Enums;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfOrganizationRepository(ContactsDbContext context) :
    EfGenericRepository<Organization>(context.Organizations),
    IOrganizationRepositoryAsync
{
    
    public async Task<IEnumerable<Organization>> GetOrganizationsByTypeAsync(OrganizationType type)
    {
        return await context.Organizations
            .AsNoTracking()
            .Where(o => o.Type == type)
            .ToListAsync();
    }

    public async Task<IEnumerable<Person>> GetPeopleFromOrganizationByIdAsync(Guid organizationId)
    {
        // SELECT * FROM Persons WHERE OrganizationId = @id
        return await context.People
            .AsNoTracking()
            .Where(p => p.Organization != null && p.Organization.Id == organizationId)
            .ToListAsync();
    }
}