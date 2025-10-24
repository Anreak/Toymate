using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.FilterDtos
{
    public class LocationOptionOutDto
    {
        public uint Id { get; set; }           
        public string Name { get; set; } = ""; 
        public int SellerCount { get; set; }
        public int ProductCount { get; set; }
    }
}
