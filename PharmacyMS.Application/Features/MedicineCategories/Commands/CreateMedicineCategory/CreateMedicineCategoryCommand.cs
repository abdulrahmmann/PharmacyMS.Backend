using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineCategories.Commands.CreateMedicineCategory
{
    public sealed record CreateMedicineCategoryCommand(CreateMedicineCategoryRequest CreateMedicineCategoryRequest) : ICommand<int>;
}
