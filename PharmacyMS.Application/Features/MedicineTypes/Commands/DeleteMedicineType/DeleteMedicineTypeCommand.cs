using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineTypes.Commands.DeleteMedicineType
{
    public sealed record DeleteMedicineTypeCommand(int MedicineTypeId) : ICommand;
}
