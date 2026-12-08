using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Authentication.Commands.Register
{
    public sealed record RegisterCommand(RegisterRequest RegisterRequest) : ICommand<int>;
}