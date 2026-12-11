using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.UserTypes.Commands.CreateUserType
{
    public sealed record CreateUserTypeCommand(CreateUserTypeRequest CreateUserTypeRequest) : ICommand<int>;
}
