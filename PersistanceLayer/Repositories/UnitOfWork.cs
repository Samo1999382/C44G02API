using DomainLayer.Contracts;
using DomainLayer.Models;

namespace PersistanceLayer.Data.Repositories;

public class UnitOfWork (StoreDbContext _storeDbContext) : IUnitOfWork
{
    private readonly Dictionary<string, object> _repositories = [];
    
    public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
    {
        var typeName = typeof(TEntity).Name;

        if (_repositories.ContainsKey(typeName))
        {
            return (IGenericRepository<TEntity, TKey>)_repositories[typeName];
        }
        else
        {
            var repo = new GenericRepository<TEntity, TKey>(_storeDbContext);
            _repositories[typeName] = repo;
            return repo;
        }
    }

    public async Task<int> SaveChangesAsync() => await _storeDbContext.SaveChangesAsync( );
}