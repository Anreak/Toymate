using AutoMapper;
using DAL.Models;
using Shared.Dtos.CartItemInDtos.InDto;
using Shared.Dtos.ProductDtos.InDto;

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
                cfg.CreateMap<InsertCartInDto, Cartitem>(MemberList.Source);
                cfg.CreateMap<UpdateCartInDto, Cartitem>(MemberList.Source);
                cfg.CreateMap<InsertProductInDto, Product>(MemberList.Source);
                cfg.CreateMap<UpdateProductInDto, Product>(MemberList.Source);

                // Or add mappings directly
                // cfg.CreateMap<Source, Destination>();
            });

            // This line validates your mappings to ensure they are configured correctly
            config.AssertConfigurationIsValid();

            Mapper = config.CreateMapper();
        }
    }
}
