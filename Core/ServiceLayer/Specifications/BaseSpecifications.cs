using System.Linq.Expressions;
using DomainLayer.Contracts;
using DomainLayer.Models;

namespace ServiceLayer.Specifications;

public abstract class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
{
    public BaseSpecifications(Expression<Func<TEntity, bool>>? criteria)
    {
        Criteria = criteria;
    }
    
    public Expression<Func<TEntity, bool>>? Criteria { get; private set; }

    public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];
    
    public Expression<Func<TEntity, object>>? OrderBy { get; private set; }
    
    public Expression<Func<TEntity, object>>? OrderByDesc { get; private set; }

    protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
    {
        IncludeExpressions.Add(includeExpression);
        
    }
    
    protected void AddOrderBy(Expression<Func<TEntity, object>> orderByExpression)
    {
        OrderBy = orderByExpression;
        
    }
    
    protected void AddOrderByDesc(Expression<Func<TEntity, object>> orderByDescExpression)
    {
        OrderByDesc = orderByDescExpression;
        
    }
    
    public int Take {get; private set;}
    public int Skip {get; private set;}
    public bool IsPagenated {get; set;}

    protected void applyPagenation(int pageSize, int pageIndex)
    {
        IsPagenated = true;
        Take = pageSize;
        Skip =  (pageIndex - 1) * pageSize;
    }
}