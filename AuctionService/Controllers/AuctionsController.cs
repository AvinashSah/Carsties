using AuctionService.Data;
using AuctionService.DTOs;
using AuctionService.Entities;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using System.Linq;
using Wolverine;
using Wolverine.EntityFrameworkCore;

namespace AuctionService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuctionsController(AuctionDbContext context, IDbContextOutbox<AuctionDbContext> outbox) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<AuctionDto>>> GetAuctions()
        {
            var auctions = await context.Auctions.OrderBy(x => x.Item.Make).ThenBy(x => x.Item.Model).ProjectToType<AuctionDto>().ToListAsync();

            return auctions;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuctionDto>> GetAuction(string id)
        {
            var auction = await context.Auctions.ProjectToType<AuctionDto>().FirstOrDefaultAsync(a => a.Id == id.ToString());
            if (auction == null) return NotFound();

            return auction;
        }

        [HttpPost]
        public async Task<ActionResult<AuctionDto>> CreateAuction(CreateAuctionDto createAuctionDto)
        {
            var auction = createAuctionDto.Adapt<Auction>();

            //TOD:Add current user as seller
            auction.Seller = "testuser";

            context.Auctions.Add(auction);

            var newAuction = auction.Adapt<AuctionCreated>();

            //Works as a transaction, if the message fails to send, the auction will not be created in the database
            //To recover a service bus failure, you can use the outbox to retry sending the message later
            await outbox.PublishAsync(newAuction);
            await outbox.SaveChangesAndFlushMessagesAsync();


            return CreatedAtAction(nameof(GetAuction), new { id = auction.Id },
                newAuction);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAuction(string id, UpdateAuctionDto updateAuctionDto)
        {
            var auction = await context.Auctions
                .Include(a => a.Item)
                .FirstOrDefaultAsync(a => a.Id == id.ToString());
            if (auction == null) return NotFound();
            if (auction.CurrentHighBid.HasValue && auction.CurrentHighBid.Value > 0)
            {
                return BadRequest("Cannot update auction with existing bids.");
            }
            //TODO:Check seller is same as current user

            var updatedAuction = updateAuctionDto.Adapt(auction.Item);

            await outbox.PublishAsync(updatedAuction);
            await outbox.SaveChangesAndFlushMessagesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAuction(string id)
        {
            var auction = await context.Auctions.FirstOrDefaultAsync(a => a.Id == id.ToString());
            if (auction == null) return NotFound();
            if (auction.CurrentHighBid.HasValue && auction.CurrentHighBid.Value > 0)
            {
                return BadRequest("Cannot delete auction with existing bids.");
            }
            //TODO:Check seller is same as current user

            context.Auctions.Remove(auction);

            await outbox.PublishAsync(auction.Adapt<AuctionDeleted>());
            await outbox.SaveChangesAndFlushMessagesAsync();

            return NoContent();
        }
    }
}
