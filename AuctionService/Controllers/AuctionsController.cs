using AuctionService.Data;
using AuctionService.DTOs;
using AuctionService.Entities;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AuctionService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuctionsController(AuctionDbContext context) : ControllerBase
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
            await context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAuction), new { id = auction.Id },
                auction.Adapt<AuctionDto>());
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

            updateAuctionDto.Adapt(auction.Item);

            await context.SaveChangesAsync();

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
            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}
