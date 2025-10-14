using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.CategoryDtos
{
    public class CategoryOutDto
    {
        public uint Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}
