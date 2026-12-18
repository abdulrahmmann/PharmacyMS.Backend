using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Medicines.Commands.RestoreMedicine
{
    public sealed record RestoreMedicineCommand(int MedicineId) : ICommand;
}
