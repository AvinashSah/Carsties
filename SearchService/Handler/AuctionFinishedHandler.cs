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

        auction.Status = "Finished";

        await client.Index("items").UpdateDocumentsAsync([auction]);
    }
}