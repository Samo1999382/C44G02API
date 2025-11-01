using System.Text.Json;
using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace PersistanceLayer.Data;

public class DataSeeding(StoreDbContext _storeDbContext) : IDataSeeding
{
    public async Task DataSeedAsync()
    {
        if ((await _storeDbContext.Database.GetPendingMigrationsAsync()).Any())
        {
            await _storeDbContext.Database.MigrateAsync();
        }

        if (!_storeDbContext.ProductBrands.Any())
        {
            var productBrandsData = File.OpenRead(@"../PersistanceLayer/DataSeed/brands.json");
            var brands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(productBrandsData);

            if (brands is not null && brands.Any())
            {
                await _storeDbContext.ProductBrands.AddRangeAsync(brands);
            }
        }
        
        if (!_storeDbContext.ProductTypes.Any())
        {
            var productTypesData = File.OpenRead(@"../PersistanceLayer/DataSeed/types.json");
            var types = await JsonSerializer.DeserializeAsync<List<ProductType>>(productTypesData);

            if (types is not null && types.Any())
            {
                _storeDbContext.ProductTypes.AddRange(types);
            }
        }
        
        if (!_storeDbContext.Products.Any())
        {
            var productsData = File.OpenRead(@"../PersistanceLayer/DataSeed/products.json");
            var products = await JsonSerializer.DeserializeAsync<List<Product>>(productsData);

            if (products is not null && products.Any())
            {
                _storeDbContext.Products.AddRange(products);
            }
        }
        
        await _storeDbContext.SaveChangesAsync();
    }
}