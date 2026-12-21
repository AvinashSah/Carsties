using Microsoft.EntityFrameworkCore;

namespace AuctionService.Data
{
    public class DbInitializer
    {
        public static void InitiallizeDb(WebApplication application)
        {
            using (var scope = application.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<AuctionDbContext>();

                // Ensure the database is created
                context.Database.Migrate();
                context.Database.EnsureCreated();
                // Seed the database with initial data if needed
                if (!context.Auctions.Any())
                {
                    context.Auctions.AddRange(AuctionSeedData.Create(DateTime.UtcNow));

                    context.SaveChanges();
                }
            }
        }
    }
}
