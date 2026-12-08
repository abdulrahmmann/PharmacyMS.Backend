using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Users;

namespace PharmacyMS.Application.Common.Interfaces
{
    public interface ITokenService
    {
        AccessToken GenerateAccessToken(User user);
        RefreshToken GenerateRefreshToken();
    }
}