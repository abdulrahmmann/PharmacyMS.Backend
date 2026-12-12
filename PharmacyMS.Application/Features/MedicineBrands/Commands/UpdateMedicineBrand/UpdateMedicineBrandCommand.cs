using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineBrands.Commands.UpdateMedicineBrand
{
    public sealed record UpdateMedicineBrandCommand(int MedicineBrandId, UpdateMedicineBrandRequest UpdateMedicineBrandRequest) : ICommand;
}
