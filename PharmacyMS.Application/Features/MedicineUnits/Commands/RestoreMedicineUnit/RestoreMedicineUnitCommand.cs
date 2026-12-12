using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineUnits.Commands.RestoreMedicineUnit
{
    public sealed record RestoreMedicineUnitCommand(int MedicineUnitId) : ICommand;
}
