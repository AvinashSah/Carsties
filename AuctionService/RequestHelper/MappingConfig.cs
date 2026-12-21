using Mapster;
using ServiceContracts;

namespace AuctionService.RequestHelper
{
    public class MappingConfig : IRegister
    {
        //DTO Mapping Registration for JSON Serialization issue with circular reference between Auction and Item entities
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Entities.Auction, DTOs.AuctionDto>()
                .Map(dest => dest.Status, src => src.Status.ToString())
                .Map(dest => dest.Make, src => src.Item.Make)
                .Map(dest => dest.Model, src => src.Item.Model)
                .Map(dest => dest.Color, src => src.Item.Color)
                .Map(dest => dest.Description, src => src.Item.Description)
                .Map(dest => dest.Year, src => src.Item.Year)
                .Map(dest => dest.Mileage, src => src.Item.Mileage)
                .Map(dest => dest.ImageUrl, src => src.Item.ImageUrl);

            //Item fields must be mapped explicitly, otherwise the event is published without the car details
            config.NewConfig<Entities.Auction, AuctionCreated>()
                .Map(dest => dest.Status, src => src.Status.ToString())
                .Map(dest => dest.Make, src => src.Item.Make)
                .Map(dest => dest.Model, src => src.Item.Model)
                .Map(dest => dest.Color, src => src.Item.Color)
                .Map(dest => dest.Description, src => src.Item.Description)
                .Map(dest => dest.Year, src => src.Item.Year)
                .Map(dest => dest.Mileage, src => src.Item.Mileage)
                .Map(dest => dest.ImageUrl, src => src.Item.ImageUrl);

            config.NewConfig<DTOs.CreateAuctionDto, Entities.Auction>()
                .Map(dest => dest.Item, src => src);

            config.NewConfig<DTOs.UpdateAuctionDto, Entities.Item>().IgnoreNullValues(true);

        }
    }
}
