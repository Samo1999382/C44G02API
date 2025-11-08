using DomainLayer.Contracts;

namespace TalabatDemo.Extentions;

public static class WebApplicationRegistration
{
    public static async Task SeedDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var seedObject = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
        await seedObject.DataSeedAsync();
    }
}