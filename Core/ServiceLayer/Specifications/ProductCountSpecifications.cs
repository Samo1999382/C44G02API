using System.Linq.Expressions;
using DomainLayer.Models;
using Shared;

namespace ServiceLayer.Specifications;

public class ProductCountSpecifications : BaseSpecifications<Product, int>
{
    public ProductCountSpecifications(ProductQueryParams queryParams) 
        : base(p=>(!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId) 
                  && (!queryParams.TypeId.HasValue || p.ProductType.Id == queryParams.TypeId) 
                  &&(string.IsNullOrEmpty(queryParams.SearchString) ||  p.Name.ToLower().Contains(queryParams.SearchString.ToLower())))
    {
    }
}