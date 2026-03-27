using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Core.Exception
{
    public class NotFoundException : ApplicationException
    {
        protected NotFoundException(string message)
            : base($"Not Found {message}")
        {
        }
    }
}
