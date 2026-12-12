using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineTypes.Commands.RestoreMedicineType
{
    public sealed record RestoreMedicineTypeCommand(int MedicineTypeId) : ICommand;
}
