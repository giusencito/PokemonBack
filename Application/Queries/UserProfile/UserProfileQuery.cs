using Common.Core.Result;
using MediatR;

namespace Application.Queries.UserProfile
{
    public record UserProfileQuery : IRequest<ResultT<UserProfileDTO>>
    {
    }
}
