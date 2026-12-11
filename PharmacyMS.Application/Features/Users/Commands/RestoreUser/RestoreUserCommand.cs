using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Users.Commands.RestoreUser
{
    public sealed record RestoreUserCommand(int UserId) : ICommand;
}
