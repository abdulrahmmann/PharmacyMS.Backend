using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Users.Commands.ChangeUserActivation
{
    public sealed record ChangeUserActivationCommand(int UserId, bool Activate) : ICommand;
}
