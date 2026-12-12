namespace PharmacyMS.Application.Features.MedicineBrands.Commands.CreateMedicineBrand
{
    public sealed record CreateMedicineBrandRequest(
        string Name,
        string? Description,
        string? ImageUrl
    );
}
