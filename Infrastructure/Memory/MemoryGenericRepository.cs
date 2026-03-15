using System.Text;
using AppCore.DTO;
using AppCore.Interfaces;
using AppCore.Models;

namespace Infrastructure.Memory;

public class MemoryGenericRepository<T> : IGenericRepositoryAsync<T>
    where T : EntityBase
{
    protected Dictionary<Guid, T> _data = new();

    public async Task<T?> FindByIdAsync(Guid id)
    {
        var result = _data.TryGetValue(id, out var value) ? value : null;
        return await Task.FromResult(result);
    }

    public async Task<IEnumerable<T>> FindAllAsync()
    {
        IEnumerable<T> result = _data.Values.ToList();
        return await Task.FromResult(result);
    }

    public async Task<T> AddAsync(T entity)
    {
        if (_data.ContainsKey(entity.Id))
        {
            throw new InvalidOperationException($"Add operation error. Entity with {entity.Id} ID already exists in database");
        }
        
        _data.Add(entity.Id, entity);
        return await Task.FromResult(entity);
    }
    
    public async Task<T> UpdateAsync(T entity)
    {
        if (!_data.ContainsKey(entity.Id))
        {
            throw new KeyNotFoundException($"Update operation error. Entity with {entity.Id} ID doesn't exists in database");
        }

        _data[entity.Id] = entity;
        return await Task.FromResult(entity);
    }
    
    public async Task<PagedResult<T>> FindPagedAsync(int page, int pageSize)
    {
        var totalCount = _data.Count;
        
        var items = _data.Values
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var result = new PagedResult<T>(items, totalCount, page, pageSize);
        return await Task.FromResult(result);
    }

    public Task RemoveById(Guid id)
    {
        if (!_data.ContainsKey(id))
        {
            throw new KeyNotFoundException($"Remove operation error. Entity with {id} ID doesn't exists in database");
        }
        
        _data.Remove(id);
        return Task.CompletedTask;
    }
}