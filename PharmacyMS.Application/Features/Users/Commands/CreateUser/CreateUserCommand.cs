using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Users.Commands.CreateUser
{
    public sealed record CreateUserCommand(CreateUserRequest CreateUserRequest) : ICommand<int>;
}
