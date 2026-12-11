using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Authentication.Commands.ChangePassword
{
    public sealed record ChangePasswordCommand(ChangePasswordRequest ChangePasswordRequest) : ICommand;
}