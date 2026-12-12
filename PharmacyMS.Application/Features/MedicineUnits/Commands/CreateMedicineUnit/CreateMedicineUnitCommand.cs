using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineUnits.Commands.CreateMedicineUnit
{
    public sealed record CreateMedicineUnitCommand(CreateMedicineUnitRequest CreateMedicineUnitRequest) : ICommand<int>;
}
