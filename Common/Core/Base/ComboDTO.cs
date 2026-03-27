using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Core.Base
{
    public record ComboDTO
    {
        public Guid Key { get; set; }
        public string Text { get; set; }
    }
}
