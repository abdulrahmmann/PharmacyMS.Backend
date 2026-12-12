using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineCategories.Commands.UpdateMedicineCategory
{
    public sealed record UpdateMedicineCategoryCommand(int MedicineCategoryId, UpdateMedicineCategoryRequest UpdateMedicineCategoryRequest) : ICommand;
}
