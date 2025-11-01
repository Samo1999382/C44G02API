using DomainLayer.Contracts;
using Microsoft.EntityFrameworkCore;
using PersistanceLayer.Data;
using PersistanceLayer.Data.Repositories;
using ServiceAbstractionLayer;
using ServiceLayer;
using ServiceLayer.MappingProfiles;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddDbContext<StoreDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<IDataSeeding, DataSeeding>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
// builder.Services.AddAutoMapper(p => p.AddProfile(new ProductProfile()));
builder.Services.AddAutoMapper((x) => { }, typeof(ServiceLayerRefrence).Assembly);
builder.Services.AddScoped<IServiceManager,  ServiceManager>();

var app = builder.Build();

using var scope = app.Services.CreateScope();
var seedObject = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
await seedObject.DataSeedAsync();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
//
// var summaries = new[]
// {
//     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
// };
//
// app.MapGet("/api/weatherforecast", () =>
//     {
//         var forecast = Enumerable.Range(1, 5).Select(index =>
//                 new WeatherForecast
//                 (
//                     DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//                     Random.Shared.Next(-20, 55),
//                     summaries[Random.Shared.Next(summaries.Length)]
//                 ))
//             .ToArray();
//         return forecast;
//     })
//     .WithName("GetWeatherForecast") 
//     .WithOpenApi();
app.UseStaticFiles();
app.MapControllers();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}