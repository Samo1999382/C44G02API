using DomainLayer.Models;
using Shared;
using Shared.DTOs;

namespace ServiceAbstractionLayer;

public interface IProductService
{
    Task<PagenatedResult<ProductDto>>  GetAllProductsAsync(ProductQueryParams queryParams);
    
    Task<ProductDto?> GetProductByIdAsync(int id);
    
    Task<IEnumerable<TypeDto>>  GetAllTypesAsync();
    
    Task<IEnumerable<BrandDto>>  GetAllBrandsAsync();
}