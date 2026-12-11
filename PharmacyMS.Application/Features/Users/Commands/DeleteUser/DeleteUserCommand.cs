using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Users.Commands.DeleteUser
{
    public sealed record DeleteUserCommand(int UserId) : ICommand;
}
