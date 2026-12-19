using Meilisearch;
using ServiceContracts;

namespace SearchService.Handler
{
    public class AuctionDeletedHandler
    {
        public async Task Handle(AuctionDeleted message, MeilisearchClient client)
        {
            await client.Index("items").DeleteOneDocumentAsync(message.Id);
        }
    }
}
