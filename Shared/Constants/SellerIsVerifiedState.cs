using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Constants
{
    public class SellerIsVerifiedState
    {
        public const uint Unverified = 0;
        public const uint Pending = 1;
        public const uint Verified = 2;
        public const uint Rejected = 3;
        public const uint Banned = 4;
    }
}
