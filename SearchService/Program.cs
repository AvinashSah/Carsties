using Meilisearch;
using SearchService.Endpoints;
using SearchService.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();

    //Configure Meilisearch client
    return new MeilisearchClient(config["Meilisearch:Url"] ?? throw new ArgumentNullException("Meilisearch:Url"),
        config["Meilisearch:ApiKey"] ?? throw new ArgumentNullException("Meilisearch:ApiKey"));

});

var app = builder.Build();

try
{
    await SearchService.Data.DbInitializer.InitDb(app);
}
catch (Exception e)
{
    Console.WriteLine($"An error occurred during application startup: {e.Message}");
}

// Configure the HTTP request pipeline.
app.MapGet("/api/search", SearchEndpoints.SearchItems);
app.MapGet("/api/search/{id}", SearchEndpoints.GetItemById);

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
