using DomainLayer.Models;

namespace DomainLayer.Contracts;

public interface IUnitOfWork
{
    public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>;

    // public IGenericRepository<Department, int> DepartmentRepository { get; }
    
    
    Task<int> SaveChangesAsync();
    
    
}