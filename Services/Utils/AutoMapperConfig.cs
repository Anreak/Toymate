using AutoMapper;
using DAL.Models;
using Shared.Dtos.CategoryDtos.InDto;
using Shared.Dtos.ChatmessageDtos;
using Shared.Dtos.DiscountDtos.InDto;
using Shared.Dtos.InsertTransactionDtos;
using Shared.Dtos.InternalbankdepositDtos;
using Shared.Dtos.PayoutDtos;
using Shared.Dtos.ProductCollectionDtos.InDto;
using Shared.Dtos.ProductDtos.InDto;
using Shared.Dtos.RefundDtos;
using Shared.Dtos.ReviewDtos.InDto;
using Shared.Dtos.ShoppingcartDtos;
using Shared.Dtos.TransactionDtos;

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
                cfg.CreateMap<InsertProductInDto, Product>(MemberList.Source);
                cfg.CreateMap<UpdateProductInDto, Product>(MemberList.Source);
                cfg.CreateMap<InsertCategoryInDto, Category>(MemberList.Source);
                cfg.CreateMap<UpdateCategoryInDto, Category>(MemberList.Source);
                cfg.CreateMap<InsertDiscountInDto, Discount>(MemberList.Source);
                cfg.CreateMap<UpdateDiscountInDto, Discount>(MemberList.Source);
                //cfg.CreateMap<InsertProductCollectionInDto, Productcollection>(MemberList.Source);
                //cfg.CreateMap<UpdateProductCollectionInDto, Productcollection>(MemberList.Source);
                cfg.CreateMap<InsertReviewInDto, Review>(MemberList.Source);
                cfg.CreateMap<UpdateReviewInDto, Review>(MemberList.Source);
                cfg.CreateMap<ShoppingcartUpdateDto, Shoppingcart>(MemberList.Source);
                cfg.CreateMap<ChatmessageInsertDto, Chatmessage>(MemberList.Source);
                cfg.CreateMap<ChatmessageUpdateDto, Chatmessage>(MemberList.Source);
                cfg.CreateMap<InternalbankdepositInsertDto, Internalbankdeposit>(MemberList.Source);
                cfg.CreateMap<PayoutInsertDto, Payout>(MemberList.Source);
                cfg.CreateMap<PayoutUpdateDto, Payout>(MemberList.Source);
                cfg.CreateMap<RefundInsertDto, Refund>(MemberList.Source);
                cfg.CreateMap<RefundUpdateDto, Refund>(MemberList.Source);
                cfg.CreateMap<TransactionInsertDto, Transaction>(MemberList.Source);
                cfg.CreateMap<TransactionUpdateDto, Transaction>(MemberList.Source);

                // Or add mappings directly
                // cfg.CreateMap<Source, Destination>();
            });

            // This line validates your mappings to ensure they are configured correctly
            config.AssertConfigurationIsValid();

            Mapper = config.CreateMapper();
        }
    }
}
