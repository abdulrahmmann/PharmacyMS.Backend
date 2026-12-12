using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineTypes.Commands.UpdateMedicineType
{
    public sealed record UpdateMedicineTypeCommand(int MedicineTypeId, UpdateMedicineTypeRequest UpdateMedicineTypeRequest) : ICommand;
}
