using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Medicines.Commands.UpdateMedicine
{
    public sealed record UpdateMedicineCommand(int MedicineId, UpdateMedicineRequest MedicineRequest) : ICommand;
}