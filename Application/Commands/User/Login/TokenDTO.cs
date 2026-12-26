using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.User.Login
{
    public record TokenDTO
    {
        public string Message { get; set; } = "";

        public string Token { get; set; } = "";
        public string RefreshToken { get; set; } = "";
    }
}
