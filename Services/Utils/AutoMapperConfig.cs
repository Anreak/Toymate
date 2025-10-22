using AutoMapper;
using DAL.Models;
using Shared.Dtos.ProductDtos.InDto;
using Shared.Dtos.CategoryDtos.InDto;
using Shared.Dtos.DiscountDtos.InDto;
using Shared.Dtos.ReviewDtos.InDto;
using Shared.Dtos.ReviewDtos.OutDto;   
using Shared.Dtos.RefundDtos.OutDto;   
using Shared.Dtos.ShoppingcartDtos;
using Shared.Dtos.ChatmessageDtos;
using Shared.Dtos.PayoutDtos;
using Shared.Dtos.InternalbankdepositDtos; 
using Shared.Dtos.InsertTransactionDtos;
using Shared.Dtos.TransactionDtos;
using Shared.Dtos.UserDtos;
using Shared.Dtos.RefundDtos;

namespace Services.Utils
{
    public static class AutoMapperConfig
    {
        public static IMapper Mapper { get; private set; }

        public static void Initialize()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.ForAllMaps((typeMap, mappingExpression) =>
                {
                    mappingExpression.ForAllOtherMembers(opt => opt.Ignore());
                });
                cfg.CreateMap<InsertProductInDto, Product>(MemberList.Source);
                cfg.CreateMap<UpdateProductInDto, Product>(MemberList.Source);
                cfg.CreateMap<InsertCategoryInDto, Category>(MemberList.Source);
                cfg.CreateMap<UpdateCategoryInDto, Category>(MemberList.Source);
                cfg.CreateMap<InsertDiscountInDto, Discount>(MemberList.Source);
                cfg.CreateMap<UpdateDiscountInDto, Discount>(MemberList.Source);
                cfg.CreateMap<InsertReviewInDto, Review>(MemberList.Source);
                cfg.CreateMap<UpdateReviewInDto, Review>(MemberList.Source);
                cfg.CreateMap<Review, ReviewViewOutDto>();
                cfg.CreateMap<RefundInsertDto, Refund>(MemberList.Source);
                cfg.CreateMap<RefundUpdateDto, Refund>(MemberList.Source);
                cfg.CreateMap<Refund, RefundViewOutDto>();
                cfg.CreateMap<ShoppingcartUpdateDto, Shoppingcart>(MemberList.Source);
                cfg.CreateMap<ChatmessageUpdateDto, Chatmessage>(MemberList.Source);
                cfg.CreateMap<PayoutInsertDto, Payout>(MemberList.Source);
                cfg.CreateMap<PayoutUpdateDto, Payout>(MemberList.Source);
                cfg.CreateMap<TransactionInsertDto, Transaction>(MemberList.Source);
                cfg.CreateMap<TransactionUpdateDto, Transaction>(MemberList.Source);
                cfg.CreateMap<UserAddressDto, Useraddress>(MemberList.Source);
            });

            config.AssertConfigurationIsValid();
            Mapper = config.CreateMapper();
        }
    }
}
