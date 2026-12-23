using BidService.Data;
using BidService.Endpoints;
using BidService.Services;
using JasperFx.Core;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ServiceContracts;
using Wolverine;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddSingleton<BidDbContext>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["IdentityServiceUrl"];
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters.ValidateAudience = false;
        options.TokenValidationParameters.NameClaimType = "username";
    });

var connString = builder.Configuration.GetConnectionString("BidDbConnection");
if (string.IsNullOrWhiteSpace(connString)) throw new ArgumentException("Connection string is not valid");


builder.Services.AddScoped<IBidRepository, BidRepository>();
builder.Services.AddScoped<AuctionGrpcClient>();

// Configure Wolverine with RabbitMQ
builder.Host.UseWolverine(options =>
{
    options.PersistMessagesWithPostgresql(connString, "bids");
    options.Policies.UseDurableOutboxOnAllSendingEndpoints();
    options.Policies.AlwaysMakeScheduledMessagesDurable();

    options.UseRabbitMq(rabbit =>
        {
            rabbit.HostName = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
            rabbit.UserName = builder.Configuration["RabbitMQ:Username"] ?? "auctionuser";
            rabbit.Password = builder.Configuration["RabbitMQ:Password"] ?? "auctionpassword";
        })
        .DeclareExchange("auction-created", ex => ex.ExchangeType = ExchangeType.Fanout)
        .DeclareExchange("bid-placed", ex => ex.ExchangeType = ExchangeType.Fanout)
        .DeclareExchange("auction-finished", ex => ex.ExchangeType = ExchangeType.Fanout)
        .BindExchange("auction-created").ToQueue("bid-auction-created")
        .AutoProvision();

    options.ListenToRabbitQueue("bid-auction-created");
    options.PublishMessage<BidPlaced>().ToRabbitExchange("bid-placed");
    options.PublishMessage<AuctionFinished>().ToRabbitExchange("auction-finished");
    
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapBidEndpoints();

try
{
    DbInitializer.InitDb(app);
}
catch (Exception e)
{
    Console.WriteLine($"Error initializing database: {e.Message}");
}

app.Run();