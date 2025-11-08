using PersistanceLayer;
using PersistanceLayer.Data;
using ServiceLayer;
using TalabatDemo.CustomMiddlewares;
using TalabatDemo.Extentions;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSwaggerServices();
builder.Services.AddControllers();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddWebApplicationServices();

var app = builder.Build();

await app.SeedDatabaseAsync();
app.UseMiddleware<CustomExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.MapControllers();

app.Run();