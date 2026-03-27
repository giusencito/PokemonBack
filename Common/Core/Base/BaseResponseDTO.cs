using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Core.Base
{
    public record BaseResponseDTO()
    {
        public string Message { get; set; } = "";
        public bool Succeeded { get; set; }
    }
    
}
