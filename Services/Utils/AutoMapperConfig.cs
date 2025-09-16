using AutoMapper;
using DAL.Models;
using Shared.Dtos.CartItemInDtos.InDto;
using Shared.Dtos.ProductDtos.InDto;
using Shared.Dtos.CategoryDtos.InDto;
using Shared.Dtos.DiscountDtos.InDto;
using Shared.Dtos.ProductCollectionDtos.InDto;
using Shared.Dtos.ProductImageDtos.InDto;
using Shared.Dtos.ReviewDtos.InDto;
using Shared.Dtos.SellerFinancialDtos.InDto;
using Shared.Dtos.UserAddressDtos.InDto;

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
                cfg.CreateMap<InsertCategoryInDto, Category>(MemberList.Source);
                cfg.CreateMap<UpdateCategoryInDto, Category>(MemberList.Source);
                cfg.CreateMap<InsertDiscountInDto, Discount>(MemberList.Source);
                cfg.CreateMap<UpdateDiscountInDto, Discount>(MemberList.Source);
                cfg.CreateMap<InsertProductCollectionInDto, Productcollection>(MemberList.Source);
                cfg.CreateMap<UpdateProductCollectionInDto, Productcollection>(MemberList.Source);
                cfg.CreateMap<InsertProductImageInDto, Productimage>(MemberList.Source);
                cfg.CreateMap<UpdateProductImageInDto, Productimage>(MemberList.Source);
                cfg.CreateMap<InsertReviewInDto, Review>(MemberList.Source);
                cfg.CreateMap<UpdateReviewInDto, Review>(MemberList.Source);
                cfg.CreateMap<InsertSellerFinancialInDto, Sellerfinancial>(MemberList.Source);
                cfg.CreateMap<UpdateSellerFinancialInDto, Sellerfinancial>(MemberList.Source);
                cfg.CreateMap<InsertUserAddressInDto, Useraddress>(MemberList.Source);
                cfg.CreateMap<UpdateUserAddressInDto, Useraddress>(MemberList.Source);

                // Or add mappings directly
                // cfg.CreateMap<Source, Destination>();
            });

            // This line validates your mappings to ensure they are configured correctly
            config.AssertConfigurationIsValid();

            Mapper = config.CreateMapper();
        }
    }
}
