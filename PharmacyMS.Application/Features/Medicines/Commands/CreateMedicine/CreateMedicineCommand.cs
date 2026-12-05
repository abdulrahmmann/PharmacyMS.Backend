using Mediator;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Medicines.Commands.CreateMedicine
{
    public sealed record CreateMedicineCommand(CreateMedicineRequest MedicineRequest) : ICommand<ServiceOperationResult>;
}