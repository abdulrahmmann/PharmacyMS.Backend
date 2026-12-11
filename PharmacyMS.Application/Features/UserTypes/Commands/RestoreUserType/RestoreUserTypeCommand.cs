using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.UserTypes.Commands.RestoreUserType
{
    public sealed record RestoreUserTypeCommand(int UserTypeId) : ICommand;
}
