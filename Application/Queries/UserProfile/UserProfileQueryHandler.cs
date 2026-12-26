using Application.Interfaces;
using Common.Core.Result;
using Domain.UserAggregate;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Queries.UserProfile
{
    internal class UserProfileQueryHandler : IRequestHandler<UserProfileQuery, ResultT<UserProfileDTO>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly ICurrentUserService currentUserService;

        public UserProfileQueryHandler(UserManager<ApplicationUser> userManager, ICurrentUserService currentUserService)
        {
            _userManager = userManager;
            this.currentUserService = currentUserService;
        }

        public async Task<ResultT<UserProfileDTO>> Handle(UserProfileQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(currentUserService.IdentityId);
            if (user == null)
                return ResultT<UserProfileDTO>.Failure(
                    ConfigurationErrors.NotFound(currentUserService.UserName));
            return ResultT<UserProfileDTO>.Success(new UserProfileDTO
            {
                Id = user.Id,
                Username = user.UserName ?? "",
                Email = user.Email ?? "",
                FirstName = user.FirstName,
                LastName = user.LastName
            });
        }
    }
}
