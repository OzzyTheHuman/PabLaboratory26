namespace AppCore.Interfaces;

public interface IContactUnitOfWork : IAsyncDisposable
{
    IPersonRepositoryAsync Persons { get; }
    IContactRepositoryAsync Contacts { get; }
    ICompanyRepositoryAsync Companies { get; }
    IOrganizationRepositoryAsync Organizations { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
