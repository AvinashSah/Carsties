using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuctionService.Entities
{
    [Table("Auctions")]
    public class Auction
    {
        [MaxLength(36)]
        public required string Id { get; set; } = Guid.NewGuid().ToString();
        public int ReservePrice { get; set; } = 0;
        public string? Seller { get; set; }
        public string? Winner { get; set; }
        public int? SoldAmount { get; set; }
        public int? CurrentHighBid { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime AuctionEnd { get; set; }
        public Status Status { get; set; }
        public required Item Item { get; set; }
    }

    public enum Status
    {
        Live,
        Finished,
        ReserveNotMet
    }

    [Table("Items")]
    public class Item
    {
        [MaxLength(36)]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        [MaxLength(100)]
        public string? Make { get; set; }
        [MaxLength(100)]
        public string? Model { get; set; }
        [MaxLength(100)]
        public string? Color { get; set; }
        [MaxLength(256)]
        public string? Description { get; set; }
        public int Year { get; set; }
        public int Mileage { get; set; }
        [MaxLength(200)]
        public required string ImageUrl { get; set; }
        public Auction? Auction { get; set; } = null;
    }
}
