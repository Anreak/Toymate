using Shared.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos
{
    public class BaseResponseDto
    {
        public ResultValue Result { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }
    }
}
