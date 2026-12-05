using Microsoft.AspNetCore.Http;
using PharmacyMS.Application.Common.Interfaces;
using System.Security.Claims;

namespace PharmacyMS.Infrastructure.Persistence.Repositories
{
    public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        public string? UserName => httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name);
    }
}
