using Microsoft.AspNetCore.SignalR;
using NotificationService.Hubs;
using ServiceContracts;

namespace NotificationService.Handlers;

public class AuctionFinishedHandler(IHubContext<NotificationHub> hubContext)
{
    public async Task Handle(AuctionFinished message)
    {
        Console.WriteLine($"=== Auction finished message recieved ===");
        await hubContext.Clients.All.SendAsync("AuctionFinished", message);
    }
}