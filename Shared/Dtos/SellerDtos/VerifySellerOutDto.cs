using Shared.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.SellerDtos
{
    public class VerifySellerOutDto
    {
        public uint Id { get; set; }
        public Guid UserId { get; set; }
        public string ShopName { get; set; } = null!;
        public string? BankCode { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? CitizenIdNumber { get; set; }
        public string? CitizenIdFrontUrl { get; set; }
        public string? CitizenIdBackUrl { get; set; }
    }
}
