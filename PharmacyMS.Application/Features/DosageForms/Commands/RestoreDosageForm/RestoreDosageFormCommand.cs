using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.DosageForms.Commands.RestoreDosageForm
{
    public sealed record RestoreDosageFormCommand(int DosageFormId) : ICommand;
}
