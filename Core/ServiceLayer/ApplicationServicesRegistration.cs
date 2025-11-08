using Microsoft.Extensions.DependencyInjection;
using ServiceAbstractionLayer;

namespace ServiceLayer;

public static class ApplicationServicesRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection Services)
    {
        Services.AddAutoMapper((x) => { }, typeof(ServiceLayerRefrence).Assembly);
        Services.AddScoped<IServiceManager,  ServiceManager>();
        
        return Services;
    }
}