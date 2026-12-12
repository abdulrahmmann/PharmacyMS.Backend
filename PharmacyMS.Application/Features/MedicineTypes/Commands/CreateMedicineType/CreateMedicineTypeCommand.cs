using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineTypes.Commands.CreateMedicineType
{
    public sealed record CreateMedicineTypeCommand(CreateMedicineTypeRequest CreateMedicineTypeRequest) : ICommand<int>;
}
