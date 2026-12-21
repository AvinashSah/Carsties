using Meilisearch;
using SearchService.Models;
using ServiceContracts;

namespace SearchService.Handler;

public class BidPlacedHandler
{
    public async Task Handle(BidPlaced message, MeilisearchClient client)
    {
        var auction = await client.Index("items").GetDocumentAsync<Item>(message.AuctionId) ??
                      throw new Exception("Auction not found");

        if (message.BidStatus.Contains("Accepted") && message.Amount > (auction.CurrentHighBid ?? 0))
        {
            auction.CurrentHighBid = message.Amount;
        }

        await client.Index("items").UpdateDocumentsAsync([auction]);
    }
}