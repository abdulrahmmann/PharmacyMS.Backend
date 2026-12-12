using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.DosageForms.Commands.UpdateDosageForm
{
    public sealed record UpdateDosageFormCommand(int DosageFormId, UpdateDosageFormRequest UpdateDosageFormRequest) : ICommand;
}
