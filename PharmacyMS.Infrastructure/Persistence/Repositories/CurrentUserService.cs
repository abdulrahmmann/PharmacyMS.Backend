using Microsoft.AspNetCore.Http;
using PharmacyMS.Application.Common.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace PharmacyMS.Infrastructure.Persistence.Repositories
{
    public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

        public int? UserId
        {
            get
            {
                var value = User?.FindFirstValue(ClaimTypes.NameIdentifier)
                            ?? User?.FindFirstValue(JwtRegisteredClaimNames.Sub);

                return int.TryParse(value, out var id) ? id : null;
            }
        }

        public string? UserName => User?.FindFirstValue(ClaimTypes.Name);
    }
}
