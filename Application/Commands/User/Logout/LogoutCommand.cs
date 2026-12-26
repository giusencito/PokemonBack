using Common.Core.Base;
using Common.Core.Result;
using MediatR;

namespace Application.Commands.User.Logout
{
    public record LogoutCommand : IRequest<ResultT<BaseResponseDTO>>
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}
