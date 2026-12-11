using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.UserTypes.Common;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.UserTypes.Queries.GetUserTypes
{
    public sealed class GetUserTypesQueryHandler(
        ICoreRepository<UserType> userTypeRepository,
        ILogger<GetUserTypesQueryHandler> logger
        ) : IQueryHandler<GetUserTypesQuery, IReadOnlyList<UserTypeResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<UserTypeResponse>>> Handle(GetUserTypesQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetUserTypesQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<UserTypeResponse>>();

            var userTypes = await userTypeRepository.GetListAsync(
                selector: UserTypeSelector,
                options: new QueryOptions<UserType>
                {
                    OrderBy = q => q.OrderBy(t => t.Name)
                },
                cancellationToken: cancellationToken);

            if (userTypes.Count == 0)
            {
                logger.LogInformation("GetUserTypes returned no user types");
                result.AddError(UserTypeErrors.NoUserTypesFound);
                return result;
            }

            logger.LogInformation("GetUserTypes returned {Count} user types", userTypes.Count);

            result.Result = userTypes;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<UserType, UserTypeResponse>> UserTypeSelector =
            userType => new UserTypeResponse(
                userType.Id,
                userType.Name,
                userType.Description,
                userType.ImageUrl,
                userType.Users.Count());
        #endregion
    }
}
