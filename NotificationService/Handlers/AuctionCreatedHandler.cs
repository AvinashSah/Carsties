using Microsoft.AspNetCore.SignalR;
using NotificationService.Hubs;
using ServiceContracts;

namespace NotificationService.Handlers;

public class AuctionCreatedHandler(IHubContext<NotificationHub> hubContext)
{
    public async Task Handle(AuctionCreated message)
    {
        Console.WriteLine($"=== Auction created message recieved ===");
        await hubContext.Clients.All.SendAsync("AuctionCreated", message);
    }
}