using Meilisearch;
using SearchService.Models;
using ServiceContracts;

namespace SearchService.Handler;

public class AuctionFinishedHandler
{
    public async Task Handle(AuctionFinished message, MeilisearchClient client)
    {
        var auction = await client.Index("items").GetDocumentAsync<Item>(message.AuctionId) ??
                      throw new Exception("Auction not found");

        if (message.ItemSold)
        {
            auction.Winner = message.Winner;
            auction.SoldAmount = message.Amount;
        }

        // Same rule and names as AuctionService (AuctionStatus), so both services report the same status
        auction.Status = auction.SoldAmount > auction.ReservePrice ? "Finished" : "ReserveNotMet";

        await client.Index("items").UpdateDocumentsAsync([auction]);
    }
}