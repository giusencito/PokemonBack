using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAggregate
{
    public class ApplicationUserRole: IdentityUserRole<string>
    {
        public ApplicationRole Role { get; private set; }
        public ApplicationUser User { get; private set; }
    }
}
