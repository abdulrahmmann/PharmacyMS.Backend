namespace PharmacyMS.Application.Common.Models
{
    public sealed record RefreshToken(
       string Token,
       DateTimeOffset AccessTokenExpiresAt);
}