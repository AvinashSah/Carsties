using Mapster;
using Meilisearch;
using SearchService.Endpoints;
using SearchService.Models;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.RabbitMQ;

//Add Mapster Global COnfig
TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();

    //Configure Meilisearch client
    return new MeilisearchClient(config["Meilisearch:Url"] ?? throw new ArgumentNullException("Meilisearch:Url"),
        config["Meilisearch:ApiKey"] ?? throw new ArgumentNullException("Meilisearch:ApiKey"));

});

// Configure Wolverine with RabbitMQ
builder.Host.UseWolverine(options =>
{
    options.UseRabbitMq(rabbit =>
    {
        rabbit.HostName = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
        rabbit.UserName = builder.Configuration["RabbitMQ:Username"] ?? "auctionuser";
        rabbit.Password = builder.Configuration["RabbitMQ:Password"] ?? "auctionpassword";
    })
    .DeclareExchange("auction-created", ex => ex.ExchangeType = ExchangeType.Fanout)
    .DeclareExchange("auction-updated", ex => ex.ExchangeType = ExchangeType.Fanout)
    .DeclareExchange("auction-deleted", ex => ex.ExchangeType = ExchangeType.Fanout)
    .DeclareExchange("auction-finished", ex => ex.ExchangeType = ExchangeType.Fanout)
    .DeclareExchange("bid-placed", ex => ex.ExchangeType = ExchangeType.Fanout)
    .BindExchange("auction-created").ToQueue("search-auction-created")
    .BindExchange("auction-updated").ToQueue("search-auction-updated")
    .BindExchange("auction-deleted").ToQueue("search-auction-deleted")
    .BindExchange("auction-finished").ToQueue("search-auction-finished")
    .BindExchange("bid-placed").ToQueue("search-bid-placed")
    .AutoProvision();

    options.ListenToRabbitQueue("search-auction-created");
    options.ListenToRabbitQueue("search-auction-updated");
    options.ListenToRabbitQueue("search-auction-deleted");
    options.ListenToRabbitQueue("search-auction-finished");
    options.ListenToRabbitQueue("search-bid-placed");
    
    //Handling general exceptions with retry and moving to error queue
    options.OnException<Exception>()
        .RetryWithCooldown(TimeSpan.FromMilliseconds(500), TimeSpan.FromMilliseconds(500), TimeSpan.FromSeconds(10),
            TimeSpan.FromSeconds(15))
        .Then.MoveToErrorQueue();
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
