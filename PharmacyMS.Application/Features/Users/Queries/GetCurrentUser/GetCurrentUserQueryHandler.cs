using MapsterMapper;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Users.Common;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Users.Queries.GetCurrentUser
{
    public class GetCurrentUserQueryHandler(
        ICurrentUserService currentUserService,
        IUserCacheService userCacheService,
        IMapper mapper,
        ILogger<GetCurrentUserQueryHandler> logger
        ) : IQueryHandler<GetCurrentUserQuery, UserDetailsResponse>
    {
        public async Task<ServiceOperationResult<UserDetailsResponse>> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken)
        {
            var result = new ServiceOperationResult<UserDetailsResponse>();

            var userId = currentUserService.UserId;

            logger.LogDebug("GetCurrentUserQueryHandler is called for UserId: {UserId}", userId);

            if (userId is null)
            {
                logger.LogWarning("GetCurrentUser failed: no user id in token");
                result.AddError(UserErrors.Unauthenticated);
                return result;
            }

            var user = await userCacheService.GetUsersByIdAsync(userId.Value, cancellationToken);

            if (user is null)
            {
                logger.LogWarning("GetCurrentUser failed: user {UserId} not found", userId);
                result.AddError(UserErrors.Unauthenticated);
                return result;
            }

            logger.LogInformation("Current user {UserId} returned successfully", userId);

            result.Result = mapper.Map<UserDetailsResponse>(user);
            return result;
        }
    }
}
