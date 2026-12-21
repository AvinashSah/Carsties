using Meilisearch;
using SearchService.Models;

namespace SearchService.Endpoints
{
    public static class SearchEndpoints
    {
        //Search endpoint for searching items with optional filters and sorting
        public static async Task<IResult> SearchItems(MeilisearchClient client, string? searchTerm,
            string? seller,
            string? winner,
            string? orderBy,
            string? filterBy,
            int pageNumber = 1,
            int pageSize = 10)
        {
            List<string> filters = new List<string>();
            if (!string.IsNullOrEmpty(seller))
            {
                filters.Add($"seller = {Quote(seller)}");
            }

            if (!string.IsNullOrEmpty(winner))
            {
                filters.Add($"winner = {Quote(winner)}");
            }

            if (!string.IsNullOrEmpty(filterBy))
            {
                var now = DateTime.UtcNow;
                var nowFilter = Quote(now.ToString("O"));
                var dateFilter = filterBy.ToLower() switch
                {
                    "live" => $"auctionEnd > {nowFilter}",
                    "finished" or "ended" => $"auctionEnd <= {nowFilter}",
                    "endingsoon" =>
                        $"auctionEnd > {nowFilter} AND auctionEnd <= {Quote(now.AddHours(10).ToString("O"))}",
                    _ => null
                };
                if (dateFilter != null)
                {
                    filters.Add(dateFilter);
                }
            }

            List<string>? sort = new List<string>();
            if (!string.IsNullOrEmpty(orderBy))
            {
                sort = orderBy.ToLower() switch
                {
                    "make" => ["make:asc", "model:asc"],
                    "model" => ["model:asc", "make:asc"],
                    "new" => ["createdAt:desc"],
                    "endingsoon" => ["auctionEnd:asc"],
                    _ => null
                };
            }


            var query = new SearchQuery();
            query.Page = pageNumber < 1 ? 1 : pageNumber;
            query.HitsPerPage = pageSize > 50 ? 50 : pageSize;
            query.Filter = filters.Count > 0 ? string.Join(" AND ", filters) : null;
            query.Sort = sort;


            var result =
                (PaginatedSearchResult<Item>)await client.Index("items").SearchAsync<Item>(searchTerm ?? "", query);

            return Results.Ok(new
            {
                results = result.Hits,
                pageCount = result.TotalPages,
                totalCount = result.TotalHits
            });
        }

        // Meilisearch needs filter values quoted when they contain spaces or punctuation (e.g. dates)
        private static string Quote(string value) =>
            $"\"{value.Replace("\\", "\\\\").Replace("\"", "\\\"")}\"";

        public static async Task<IResult> GetItemById(MeilisearchClient client, string id)
        {
            try
            {
                var index = client.Index("items");
                var result = await index.GetDocumentAsync<Item>(id);
                if (result == null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(result);
            }
            catch (MeilisearchApiError ex) when (ex.Code == "document_not_found")
            {
                return Results.NotFound();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error retrieving item by ID: {e.Message}");
                return Results.Problem("An error occurred while retrieving the item.");
            }
        }
    }
}