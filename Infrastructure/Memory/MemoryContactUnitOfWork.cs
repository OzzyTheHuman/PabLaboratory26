using AppCore.Interfaces;

namespace Infrastructure.Memory;

public class MemoryContactUnitOfWork (
    IPersonRepositoryAsync persons, 
    ICompanyRepositoryAsync companies, 
    IOrganizationRepositoryAsync organizations, 
    IContactRepositoryAsync contacts) : IContactUnitOfWork
{
    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }

    public IPersonRepositoryAsync Persons => persons;
    public IContactRepositoryAsync Contacts => contacts;
    public ICompanyRepositoryAsync Companies => companies;
    public IOrganizationRepositoryAsync Organizations => organizations;
    
    public async Task<int> SaveChangesAsync()
    {
        return await Task.FromResult(0);
    }

    public Task BeginTransactionAsync()
    {
        return Task.CompletedTask;
    }

    public Task CommitTransactionAsync()
    {
        return Task.CompletedTask;
    }

    public Task RollbackTransactionAsync()
    {
        return Task.CompletedTask;
    }
}