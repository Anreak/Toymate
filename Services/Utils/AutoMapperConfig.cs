using AutoMapper;
using DAL.Models;
using Shared.Dtos.CartItemDtos;
using Shared.Dtos.ProductDtos;

namespace Services.Utils
{
    public static class AutoMapperConfig
    {
        public static IMapper Mapper { get; private set; }

        public static void Initialize()
        {
            var config = new MapperConfiguration(cfg =>
            {
                // You can add your profiles here
                cfg.CreateMap<InsertCartInDto, Cartitem>();
                cfg.CreateMap<UpdateCartInDto, Cartitem>();
                cfg.CreateMap<InsertProductInDto, Product>();
                cfg.CreateMap<UpdateProductInDto, Product>();

                // Or add mappings directly
                // cfg.CreateMap<Source, Destination>();
            });

            // This line validates your mappings to ensure they are configured correctly
            config.AssertConfigurationIsValid();

            Mapper = config.CreateMapper();
        }
    }
}
