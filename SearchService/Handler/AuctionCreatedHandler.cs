using Mapster;
using Meilisearch;
using SearchService.Models;
using ServiceContracts;

namespace SearchService.Handler
{
    public class AuctionCreatedHandler
    {
        public async Task Handle(AuctionCreated message, MeilisearchClient client)
        {
            var item = message.Adapt<Item>();//Turn this into Items using maspter
            await client.Index("items").AddDocumentsAsync(new List<Item> { item });//Add to meilisearch
        }
    }
}
