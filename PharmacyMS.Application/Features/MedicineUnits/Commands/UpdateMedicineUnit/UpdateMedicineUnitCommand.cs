using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineUnits.Commands.UpdateMedicineUnit
{
    public sealed record UpdateMedicineUnitCommand(int MedicineUnitId, UpdateMedicineUnitRequest UpdateMedicineUnitRequest) : ICommand;
}
