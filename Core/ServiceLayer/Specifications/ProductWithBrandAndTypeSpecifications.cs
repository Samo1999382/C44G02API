using DomainLayer.Models;
using Shared;

namespace ServiceLayer.Specifications;

public class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product, int>
{
    public ProductWithBrandAndTypeSpecifications(ProductQueryParams queryParams) 
        : base(p=>(!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId) 
                  && (!queryParams.TypeId.HasValue || p.ProductType.Id == queryParams.TypeId) 
                  &&(string.IsNullOrEmpty(queryParams.SearchString) ||  p.Name.ToLower().Contains(queryParams.SearchString.ToLower())))
    {
        AddInclude(x => x.ProductBrand);
        AddInclude(x => x.ProductType);
        

        switch (queryParams.SortingOption)
        {
            case ProductSortingOptions.NameAsc:
                AddOrderBy(p => p.Name);
                break;
            case ProductSortingOptions.NameDesc:
                AddOrderByDesc(p => p.Name);
                break;
            case ProductSortingOptions.PriceAsc:
                AddOrderBy(p => p.Price);
                break;
            case ProductSortingOptions.PriceDesc:
                AddOrderByDesc(p => p.Price);
                break;
            default:
                break;
        }
        
        applyPagenation(queryParams.PageSize, queryParams.PageIndex);
    }
    
    public ProductWithBrandAndTypeSpecifications(int id) : base(p=>p.Id == id)
    {
        AddInclude(x => x.ProductBrand);
        AddInclude(x => x.ProductType);
    }
}