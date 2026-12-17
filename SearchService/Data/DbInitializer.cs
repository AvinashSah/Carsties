using Meilisearch;
using System.Data;
using System.Text.Json;

namespace SearchService.Data
{
    public class DbInitializer
    {
        private const string IndexUid = "items";

        // Initialize the database and create the index if it doesn't exist
        public static async Task InitDb(WebApplication app)
        {
            //Service locator pattern to get the Meilisearch client from the DI container
            var client = app.Services.GetRequiredService<MeilisearchClient>();

            // Check if the index exists
            if (await IndexHasDocuments(client))
            {
                Console.WriteLine("Index already exists and has documents. Updating settings.");
                var index = client.Index(IndexUid);
                // Update settings for the existing index
                var settingsTask = await index.UpdateSettingsAsync(new Settings
                {
                    FilterableAttributes = ["reservePrice", "seller", "winner", "soldAmount", "currentHighBid", "createdAt", "updatedAt", "auctionEnd", "status", "make", "model", "color", "year", "mileage"],
                    SortableAttributes = ["reservePrice", "soldAmount", "currentHighBid", "createdAt", "updatedAt", "auctionEnd", "year", "mileage", "make", "model"],
                    SearchableAttributes = ["make", "model", "color", "description"]
                });
                // Wait for the settings update task to complete
                await client.WaitForTaskAsync(settingsTask.TaskUid);
                return;
            }
            // If the index doesn't exist or has no documents, create it and add documents
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "auctions.json");
            // Check if the JSON file exists
            await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            // Deserialize the JSON file into a list of Item objects
            var items = await JsonSerializer.DeserializeAsync<List<Models.Item>>(stream, options);

            if (items == null || !items.Any())
            {
                Console.WriteLine("No items found in the JSON file. Skipping initialization.");
                return;
            }
            else
            {
                var index = client.Index(IndexUid);
                var addTask = await index.AddDocumentsAsync(items, primaryKey: "id");
                await client.WaitForTaskAsync(addTask.TaskUid);

                var settingsTask = await index.UpdateSettingsAsync(new Settings
                {
                    FilterableAttributes = ["reservePrice", "seller", "winner", "soldAmount", "currentHighBid", "createdAt", "updatedAt", "auctionEnd", "status", "make", "model", "color", "year", "mileage"],
                    SortableAttributes = ["reservePrice", "soldAmount", "currentHighBid", "createdAt", "updatedAt", "auctionEnd", "year", "mileage", "make", "model"],
                    SearchableAttributes = ["make", "model", "color", "description"]
                });
                await client.WaitForTaskAsync(settingsTask.TaskUid);
                Console.WriteLine($"Index created and documents added successfully {items.Count} items");
            }


        }

        // Check if the index exists and has documents
        private static async Task<bool> IndexHasDocuments(MeilisearchClient client)
        {
            var indexes = await client.GetAllIndexesAsync();
            if (indexes.Results.Any(i => i.Uid == IndexUid))
            {
                var index = await client.GetIndexAsync(IndexUid);
                var stats = await index.GetStatsAsync();
                return stats.NumberOfDocuments > 0;
            }
            else
            {
                return false;
            }
        }
    }
}
