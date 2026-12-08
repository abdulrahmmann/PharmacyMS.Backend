using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Users;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PharmacyMS.Infrastructure.Authentication
{
    public class TokenService(IOptions<JwtOptions> jwtOptions) : ITokenService
    {
        private readonly JwtOptions _jwtOptions = jwtOptions.Value;

        public AccessToken GenerateAccessToken(User user)
        {
            var now = DateTimeOffset.UtcNow;
            var tokenExpiration = now.AddMinutes(_jwtOptions.AccessTokenMinutes).UtcDateTime;

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName!),
                new(ClaimTypes.Email, user.Email!),
                new("user_type_id", user.UserTypeId.ToString())
            };

            if (user.BranchId.HasValue)
            {
                claims.Add(new Claim("user-branch_id", user.BranchId.Value.ToString()));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: tokenExpiration,
                signingCredentials: credentials
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

            var result = new AccessToken(accessToken, tokenExpiration);

            return result;

        }

        public RefreshToken GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            var refreshToken = Base64UrlEncoder.Encode(randomBytes);

            var expiresAt = DateTimeOffset.UtcNow.AddDays(_jwtOptions.RefreshTokenDays);

            var result = new RefreshToken(refreshToken, expiresAt);

            return result;
        }
    }
}