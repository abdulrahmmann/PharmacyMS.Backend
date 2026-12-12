using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.DosageForms.Commands.CreateDosageForm
{
    public sealed record CreateDosageFormCommand(CreateDosageFormRequest CreateDosageFormRequest) : ICommand<int>;
}
