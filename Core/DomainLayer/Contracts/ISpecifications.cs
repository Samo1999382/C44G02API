using System.Linq.Expressions;
using DomainLayer.Models;

namespace DomainLayer.Contracts;

public interface   ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
{
    public Expression<Func<TEntity, bool>>? Criteria { get; }
    
    public List<Expression<Func<TEntity, object>>>? IncludeExpressions { get; }
    
    public Expression<Func<TEntity, object>>? OrderBy { get; }
    
    public Expression<Func<TEntity, object>>? OrderByDesc { get; }
    
    public int Take {get;}
    public int Skip {get;}
    public bool IsPagenated {get;}
}