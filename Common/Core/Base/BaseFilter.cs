using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Core.Base
{
    public record class BaseFilter
    {
        public int Skip {  get; set; }
        public int Take { get; set; }
    }
}
