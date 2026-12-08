using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Authentication.Commands.Login
{
    public sealed record LoginCommand(LoginRequest LoginRequest) : ICommand<LoginResponse>;
}