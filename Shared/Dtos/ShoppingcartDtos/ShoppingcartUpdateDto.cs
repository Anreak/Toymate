using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.ShoppingcartDtos
{
    public class ShoppingcartUpdateDto
    {
        public uint Id { get; set; }

        [Required]  
        public Guid UserId { get; set; }

    }
}
