using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models;
using ServiceAbstractionLayer;
using ServiceLayer.Specifications;
using Shared;
using Shared.DTOs;

namespace ServiceLayer;

public class ProductService (IUnitOfWork _unitOfWork, IMapper _mapper) : IProductService
{
    public async Task<PagenatedResult<ProductDto>> GetAllProductsAsync(ProductQueryParams queryParams)
    {
        var repo =  _unitOfWork.GetRepository<Product, int>();
        var specs = new ProductWithBrandAndTypeSpecifications(queryParams);
        var products = await repo.GetAllAsync(specs);
        var productDtos = _mapper.Map<IEnumerable<ProductDto>>(products);
        var countSpec = new ProductCountSpecifications(queryParams);
        var totalCount = await repo.CountAsync(countSpec);
        var pegenatedResult = new PagenatedResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, totalCount, productDtos);
        return pegenatedResult;
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var specs = new ProductWithBrandAndTypeSpecifications(id);
        var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(specs);
        var productDto = _mapper.Map<ProductDto>(product);
        
        if(product is null) throw new ProductNotFound(productDto.Id);
        
        return productDto;
    }

    public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
    {
        var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
        var typesDtos = _mapper.Map<IEnumerable<TypeDto>>(types);
        return typesDtos;
    }

    public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
    {
        var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
        var brandsDtos = _mapper.Map<IEnumerable<BrandDto>>(brands);
        return brandsDtos;
    }
}