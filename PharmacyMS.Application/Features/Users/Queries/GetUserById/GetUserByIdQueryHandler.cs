using MapsterMapper;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Users.Common;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Users.Queries.GetUserById
{
    public class GetUserByIdQueryHandler(
        IUserCacheService userCacheService,
        IMapper mapper,
        ILogger<GetUserByIdQueryHandler> logger
        ) : IQueryHandler<GetUserByIdQuery, UserDetailsResponse>
    {
        public async Task<ServiceOperationResult<UserDetailsResponse>> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetUserByIdQueryHandler is called with UserId: {UserId}", query.UserId);

            var result = new ServiceOperationResult<UserDetailsResponse>();

            if (query.UserId <= 0)
            {
                logger.LogWarning("GetUserById validation failed: invalid UserId {UserId}", query.UserId);
                result.AddError(Error.Validation("User.Id", "User id must be greater than 0."));
                return result;
            }

            var user = await userCacheService.GetUsersByIdAsync(query.UserId, cancellationToken);

            if (user is null)
            {
                logger.LogWarning("User {UserId} not found", query.UserId);
                result.AddError(UserErrors.NotFound);
                return result;
            }

            logger.LogInformation("User {UserId} returned successfully", query.UserId);

            result.Result = mapper.Map<UserDetailsResponse>(user);
            return result;
        }
    }
}
