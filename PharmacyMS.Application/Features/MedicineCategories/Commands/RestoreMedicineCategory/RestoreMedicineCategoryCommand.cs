using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineCategories.Commands.RestoreMedicineCategory
{
    public sealed record RestoreMedicineCategoryCommand(int MedicineCategoryId) : ICommand;
}
