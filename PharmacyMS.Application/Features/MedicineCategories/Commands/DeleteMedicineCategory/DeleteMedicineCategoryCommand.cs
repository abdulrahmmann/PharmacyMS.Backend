using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineCategories.Commands.DeleteMedicineCategory
{
    public sealed record DeleteMedicineCategoryCommand(int MedicineCategoryId) : ICommand;
}
