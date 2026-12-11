using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.UserTypes.Commands.UpdateUserType
{
    public sealed record UpdateUserTypeCommand(int UserTypeId, UpdateUserTypeRequest UpdateUserTypeRequest) : ICommand;
}
