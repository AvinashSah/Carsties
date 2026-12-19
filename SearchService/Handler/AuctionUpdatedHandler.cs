using Meilisearch;
using ServiceContracts;

namespace SearchService.Handler
{
    public class AuctionUpdatedHandler
    {
        public async Task Handle(AuctionUpdated message, MeilisearchClient client)
        {
            await client.Index("items").UpdateDocumentsAsync([message]);
        }
    }
}
