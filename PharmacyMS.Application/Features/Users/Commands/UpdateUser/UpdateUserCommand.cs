using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Users.Commands.UpdateUser
{
    public sealed record UpdateUserCommand(int UserId, UpdateUserRequest UpdateUserRequest) : ICommand;
}
