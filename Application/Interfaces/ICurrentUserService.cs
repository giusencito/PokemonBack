using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICurrentUserService
    {
        string UserName { get; }
        string IdentityId { get; }
        string Email { get; }
    }
}
