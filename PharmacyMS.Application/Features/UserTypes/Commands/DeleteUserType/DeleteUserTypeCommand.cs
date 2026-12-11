using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.UserTypes.Commands.DeleteUserType
{
    public sealed record DeleteUserTypeCommand(int UserTypeId) : ICommand;
}
