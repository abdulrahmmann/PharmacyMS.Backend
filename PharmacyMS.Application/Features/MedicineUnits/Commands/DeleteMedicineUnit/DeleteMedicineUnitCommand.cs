using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineUnits.Commands.DeleteMedicineUnit
{
    public sealed record DeleteMedicineUnitCommand(int MedicineUnitId) : ICommand;
}
