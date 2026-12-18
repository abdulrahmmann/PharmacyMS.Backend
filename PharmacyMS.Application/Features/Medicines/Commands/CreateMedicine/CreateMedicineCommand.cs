using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Medicines.Commands.CreateMedicine
{
    public sealed record CreateMedicineCommand(CreateMedicineRequest MedicineRequest) : ICommand<int>;
}
