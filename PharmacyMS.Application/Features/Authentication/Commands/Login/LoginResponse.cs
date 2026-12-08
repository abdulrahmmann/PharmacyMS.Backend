namespace PharmacyMS.Application.Features.Authentication.Commands.Login
{
    public sealed record LoginResponse(
        string AccessToken,
        DateTimeOffset AccessTokenExpiresAt,
        string RefreshToken,
        DateTimeOffset RefreshTokenExpiresAt);
}
