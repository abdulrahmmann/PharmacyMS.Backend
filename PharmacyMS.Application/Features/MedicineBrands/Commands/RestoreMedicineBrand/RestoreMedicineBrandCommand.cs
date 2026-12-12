using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineBrands.Commands.RestoreMedicineBrand
{
    public sealed record RestoreMedicineBrandCommand(int MedicineBrandId) : ICommand;
}
