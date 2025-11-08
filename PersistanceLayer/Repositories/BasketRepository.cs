using System.Text.Json;
using DomainLayer.Contracts;
using DomainLayer.Models.BasketModels;
using StackExchange.Redis;

namespace PersistanceLayer.Data.Repositories;

public class BasketRepository(IConnectionMultiplexer connection) : IBasketRepository
{
    private readonly IDatabase _database = connection.GetDatabase();
    
    public async Task<CustomerBasket?> GetBasketAsync(string key)
    {
        var basket = await _database.StringGetAsync(key);
        if (basket.IsNullOrEmpty)
            return null;
        
        return JsonSerializer.Deserialize<CustomerBasket>(basket!);
    }

    public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLive = null)
    {
        var jsonBasket = JsonSerializer.Serialize(basket);
        var isCreatedOrUpdated = await _database.StringSetAsync(basket.Id, jsonBasket, timeToLive?? TimeSpan.FromDays(30));
        if (!isCreatedOrUpdated)
            return null;
        
        return basket;
    }

    public async Task<bool> DeleteBasketAsync(string key)
    {
        return await _database.KeyDeleteAsync(key);
    }
}