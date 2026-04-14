using AppCore.Interfaces;
using Infrastructure.EntityFramework.Context;
using System.Threading.Tasks;

namespace Infrastructure.EntityFramework.UnitOfWork;

public class EfContactsUnitOfWork : IContactUnitOfWork, IAsyncDisposable
{
    private readonly ICompanyRepositoryAsync _companies;
    private readonly IContactRepositoryAsync _contacts;
    private readonly IOrganizationRepositoryAsync _organizations;
    private readonly IPersonRepositoryAsync _persons;
    private readonly ContactsDbContext _context;

    public EfContactsUnitOfWork(
        ICompanyRepositoryAsync companyRepository,
        IContactRepositoryAsync contactRepository,
        IOrganizationRepositoryAsync organizationRepository,
        IPersonRepositoryAsync personRepository,
        ContactsDbContext context)
    {
        _companies = companyRepository;
        _contacts = contactRepository;
        _organizations = organizationRepository;
        _persons = personRepository;
        _context = context;
    }

    public ICompanyRepositoryAsync Companies => _companies;
    public IContactRepositoryAsync Contacts => _contacts;
    public IOrganizationRepositoryAsync Organizations => _organizations;
    public IPersonRepositoryAsync Persons => _persons;

    public ValueTask DisposeAsync()
    {
        return _context.DisposeAsync();
    } 

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public Task BeginTransactionAsync()
    {
        return _context.Database.BeginTransactionAsync();
    }

    public Task CommitTransactionAsync()
    {
        return _context.Database.CommitTransactionAsync();
    }

    public Task RollbackTransactionAsync()
    {
        return _context.Database.RollbackTransactionAsync();
    }
}
