namespace PharmacyMS.Application.Features.MedicineBrands.Commands.UpdateMedicineBrand
{
    public sealed record UpdateMedicineBrandRequest(
        string Name,
        string? Description,
        string? ImageUrl
    );
}
