using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Core.Exception
{
    public class BadRequestException : ApplicationException
    {
        protected BadRequestException(string message)
            : base($"Bad Request {message}")
        {
        }
    }
}
