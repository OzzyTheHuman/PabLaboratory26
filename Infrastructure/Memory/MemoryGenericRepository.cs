using System.Text;
using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;

namespace Infrastructure.Memory;

public class MemoryGenericRepository<T> : IGenericRepositoryAsync<T>
    where T : EntityBase
{
    protected Dictionary<Guid, T> _data = new();

    public Task<T?> FindByIdAsync(Guid id)
    {
        var result = _data.TryGetValue(id, out var value) ? value : null;
        return Task.FromResult(result);
    }

    public Task<IEnumerable<T>> FindAllAsync()
    {
        
        IEnumerable<T> result = _data.Values.ToList();
        return Task.FromResult(result);
    }

    public Task<T> AddAsync(T entity)
    {
        if (_data.ContainsKey(entity.Id))
        {
            throw new InvalidOperationException($"Add operation error. Entity with {entity.Id} ID already exists in database");
        }
        
        _data.Add(entity.Id, entity);
        return Task.FromResult(entity);
    }
    
    public Task<T> UpdateAsync(T entity)
    {
        if (!_data.ContainsKey(entity.Id))
        {
            throw new KeyNotFoundException($"Update operation error. Entity with {entity.Id} ID doesn't exists in database");
        }

        _data[entity.Id] = entity;
        return Task.FromResult(entity);
    }
    
    public Task<PagedResult<T>> FindPagedAsync(int page, int pageSize)
    {
        var totalCount = _data.Count;
        
        var items = _data.Values
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var result = new PagedResult<T>(items, totalCount, page, pageSize);
        return Task.FromResult(result);
    }

    public Task RemoveByIdAsync(Guid id)
    {
        if (!_data.ContainsKey(id))
        {
            throw new KeyNotFoundException($"Remove operation error. Entity with {id} ID doesn't exists in database");
        }
        
        _data.Remove(id);
        return Task.CompletedTask;
    }
}