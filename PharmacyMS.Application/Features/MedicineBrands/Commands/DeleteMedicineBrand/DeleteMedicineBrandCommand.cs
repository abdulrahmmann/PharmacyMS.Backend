using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineBrands.Commands.DeleteMedicineBrand
{
    public sealed record DeleteMedicineBrandCommand(int MedicineBrandId) : ICommand;
}
