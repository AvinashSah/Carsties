using Microsoft.AspNetCore.SignalR;
using NotificationService.Hubs;
using ServiceContracts;

namespace NotificationService.Handlers;

public class BidPlacedHandler(IHubContext<NotificationHub> hubContext)
{
    public async Task Handle(BidPlaced message)
    {
        Console.WriteLine($"=== Bid Placed message recieved ===");
        await hubContext.Clients.All.SendAsync("BidPlaced", message);
    }
}