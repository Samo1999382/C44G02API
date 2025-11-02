using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace PersistanceLayer.Data.Repositories;

public class GenericRepository<TEntity, TKey> (StoreDbContext _storeDbContext) : IGenericRepository<TEntity, TKey> 
    where TEntity : BaseEntity<TKey>
{
    public async Task<IEnumerable<TEntity>> GetAllAsync() => await _storeDbContext.Set<TEntity>().ToListAsync();

    public async Task<TEntity?> GetByIdAsync(TKey id) => await _storeDbContext.Set<TEntity>().FindAsync(id);

    public async Task AddAsync(TEntity entity) => await _storeDbContext.Set<TEntity>().AddAsync(entity);


    public void Update(TEntity entity) => _storeDbContext.Set<TEntity>().Update(entity);

    public void Remove(TEntity entity) => _storeDbContext.Set<TEntity>().Remove(entity);
    public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> spec)
    {
        return await SpecificationsEvaluator.CreateQuery(_storeDbContext.Set<TEntity>(), spec).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec)
    {
        return await SpecificationsEvaluator.CreateQuery(_storeDbContext.Set<TEntity>(), spec).ToListAsync();
    }

    public async Task<int> CountAsync(ISpecifications<TEntity, TKey> spec)
    {
        return await SpecificationsEvaluator.CreateQuery(_storeDbContext.Set<TEntity>(), spec).CountAsync();
    }
}