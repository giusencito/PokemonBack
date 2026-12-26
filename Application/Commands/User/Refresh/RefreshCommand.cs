using Application.Commands.User.Login;
using Common.Core.Result;
using MediatR;

namespace Application.Commands.User.Refresh
{
    public record RefreshCommand : IRequest<ResultT<TokenDTO>>
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}
