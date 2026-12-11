using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Users.Commands.ChangeUserLockout
{
    public sealed record ChangeUserLockoutCommand(int UserId, bool Lock) : ICommand;
}
