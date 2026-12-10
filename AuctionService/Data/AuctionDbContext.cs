using Microsoft.EntityFrameworkCore;

namespace AuctionService.Data
{
    public class AuctionDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Entities.Auction> Auctions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Entities.Auction>()
                .HasOne(i=>i.Item)
                .WithOne(a => a.Auction)
                .HasForeignKey<Entities.Item>(i => i.Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
