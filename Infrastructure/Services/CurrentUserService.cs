using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        string ICurrentUserService.IdentityId => GetIdentityId();

        string ICurrentUserService.UserName => GetUserName();

        string ICurrentUserService.Email => GetEmail();

        public string GetUserName()
        {
            var Identity = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name);
            return Identity ?? "";
        }

        public string GetEmail()
        {
            var Identity = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);
            return Identity ?? "";
        }
        public string GetIdentityId()
        {
            var Identity = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Identity ?? "";
        }
    }
}
