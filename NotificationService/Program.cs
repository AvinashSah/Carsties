using NotificationService.Hubs;
using ServiceContracts;
using Wolverine;
using Wolverine.RabbitMQ;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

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
        .DeclareExchange("auction-finished", ex => ex.ExchangeType = ExchangeType.Fanout)
        .DeclareExchange("bid-placed", ex => ex.ExchangeType = ExchangeType.Fanout)
        .BindExchange("auction-created").ToQueue("notification-auction-created")
        .BindExchange("auction-finished").ToQueue("notification-auction-finished")
        .BindExchange("bid-placed").ToQueue("notification-bid-placed")
        .AutoProvision();

    options.ListenToRabbitQueue("notification-auction-created");
    options.ListenToRabbitQueue("notification-auction-finished");
    options.ListenToRabbitQueue("notification-bid-placed");
});

var app = builder.Build();

app.MapHub<NotificationHub>("/notifications");

app.Run();