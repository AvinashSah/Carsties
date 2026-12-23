using AuctionService.Data;
using AuctionService.Errors;
using AuctionService.Services;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);

var builder = WebApplication.CreateBuilder(args);

var connString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connString))
{
    throw new InvalidOperationException("Connection string not found.");
}


// Add services to the container.
// Anything like dependency injection, database context, and other services can be added here.

builder.Services.AddControllers();
builder.Services.AddGrpc();
builder.Services.AddDbContextWithWolverineIntegration<AuctionDbContext>(options => { options.UseNpgsql(connString); });

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["IdentityServiceUrl"];
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters.ValidateAudience = false;
        options.TokenValidationParameters.NameClaimType = "username";
    });

// Configure Wolverine with RabbitMQ
builder.Host.UseWolverine(options =>
{
    options.PersistMessagesWithPostgresql(connString, "auctions-rmq");
    options.UseEntityFrameworkCoreTransactions();
    options.Policies.UseDurableOutboxOnAllSendingEndpoints();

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
        .BindExchange("auction-finished").ToQueue("auction-auction-finished")
        .BindExchange("bid-placed").ToQueue("auction-bid-placed")
        .AutoProvision();

    options.PublishMessage<AuctionCreated>().ToRabbitExchange("auction-created");
    options.PublishMessage<AuctionUpdated>().ToRabbitExchange("auction-updated");
    options.PublishMessage<AuctionDeleted>().ToRabbitExchange("auction-deleted");

    options.ListenToRabbitQueue("wolverine-dead-letter-queue");
    options.ListenToRabbitQueue("auction-auction-finished");
    options.ListenToRabbitQueue("auction-bid-placed");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// Anything like middleware, exception handling, and routing can be configured here.

//app.UseAuthorization();
app.UseExceptionHandler();

app.MapControllers();
app.MapGrpcService<AuctionGrpcServer>();

try
{
    DbInitializer.InitiallizeDb(app);
}
catch (Exception e)
{
    Console.WriteLine($"Error Initializing Database : {e.Message}");
}

app.Run();