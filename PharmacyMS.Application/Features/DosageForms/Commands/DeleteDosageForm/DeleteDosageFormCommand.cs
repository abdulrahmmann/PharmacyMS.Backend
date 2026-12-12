using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.DosageForms.Commands.DeleteDosageForm
{
    public sealed record DeleteDosageFormCommand(int DosageFormId) : ICommand;
}
