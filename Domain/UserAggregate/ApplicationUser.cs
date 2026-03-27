using Domain.TeamAggregate;
using Microsoft.AspNetCore.Identity;

namespace Domain.UserAggregate
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public ICollection<ApplicationUserRole> UserRoles { get; private set; }

        public ICollection<Team> Teams { get; private set; }
    }
}
