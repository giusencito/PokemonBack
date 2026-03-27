using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Configurations
{
    public class JwtConfig
    {
        public byte TokenExpires {  get; set; }
        public string TokenSecretKey { get; set; } = string.Empty;
        public string JwtIssuer { get; set; } = string.Empty;
    }
}
