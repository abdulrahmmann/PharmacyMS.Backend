namespace PharmacyMS.Domain.Common.ValueObjects
{
    public sealed record Address(
        string Country,
        string City,
        string Street,
        decimal? Latitude = null,
        decimal? Longitude = null);
}