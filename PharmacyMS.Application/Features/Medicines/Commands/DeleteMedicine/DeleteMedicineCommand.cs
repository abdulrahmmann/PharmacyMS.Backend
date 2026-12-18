using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Medicines.Commands.DeleteMedicine
{
    public sealed record DeleteMedicineCommand(int MedicineId) : ICommand;
}
