using DomainLayer.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PersistanceLayer.Data;
using PersistanceLayer.Data.Repositories;
using StackExchange.Redis;

namespace PersistanceLayer;

public static class InfrastructureServicesRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection Services,  IConfiguration _configuration)
    {
        Services.AddDbContext<StoreDbContext>(options =>
        {
            options.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"));
        });
        Services.AddScoped<IDataSeeding, DataSeeding>();
        Services.AddScoped<IUnitOfWork, UnitOfWork>();
        Services.AddScoped<IBasketRepository, BasketRepository>();
        Services.AddSingleton<IConnectionMultiplexer>( (_) => ConnectionMultiplexer.Connect(_configuration.GetConnectionString("RedisConnectionString") ?? string.Empty));
        
        return Services;
    }
}