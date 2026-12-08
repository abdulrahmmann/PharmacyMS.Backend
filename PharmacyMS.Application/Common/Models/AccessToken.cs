namespace PharmacyMS.Application.Common.Models
{
    public sealed record AccessToken(
        string Token,
        DateTimeOffset AccessTokenExpiresAt);
}