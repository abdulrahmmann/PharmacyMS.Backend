using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineBrands.Commands.CreateMedicineBrand
{
    public sealed record CreateMedicineBrandCommand(CreateMedicineBrandRequest CreateMedicineBrandRequest) : ICommand<int>;
}
