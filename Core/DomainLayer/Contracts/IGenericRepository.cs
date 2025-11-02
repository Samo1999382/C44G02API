using DomainLayer.Models;

namespace DomainLayer.Contracts;

public interface IGenericRepository <TEntity, TKey> where TEntity : BaseEntity<TKey>
{
    Task<IEnumerable<TEntity>> GetAllAsync();
    
    Task<TEntity?> GetByIdAsync(TKey id);
    
    Task AddAsync(TEntity entity);
    
    void Update(TEntity entity);
    
    void Remove(TEntity entity);
    
    Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> spec);
    Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec);
    
    Task<int> CountAsync(ISpecifications<TEntity, TKey> spec);
}