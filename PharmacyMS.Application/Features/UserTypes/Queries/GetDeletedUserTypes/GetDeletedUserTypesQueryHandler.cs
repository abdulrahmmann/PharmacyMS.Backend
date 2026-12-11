using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.UserTypes.Queries.GetDeletedUserTypes
{
    public sealed class GetDeletedUserTypesQueryHandler(
        ICoreRepository<UserType> userTypeRepository,
        ILogger<GetDeletedUserTypesQueryHandler> logger
        ) : IQueryHandler<GetDeletedUserTypesQuery, IReadOnlyList<GetDeletedUserTypesResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetDeletedUserTypesResponse>>> Handle(GetDeletedUserTypesQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetDeletedUserTypesQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetDeletedUserTypesResponse>>();

            var userTypes = await userTypeRepository.GetListAsync(
                selector: DeletedUserTypeSelector,
                options: new QueryOptions<UserType>
                {
                    IncludeSoftDeletion = true,
                    Predicate = t => t.SoftDeletedOn != null,
                    OrderBy = q => q.OrderByDescending(t => t.SoftDeletedOn).ThenBy(t => t.Id)
                },
                cancellationToken: cancellationToken);

            if (userTypes.Count == 0)
            {
                logger.LogInformation("GetDeletedUserTypes returned no user types");
                result.AddError(UserTypeErrors.NoUserTypesFound);
                return result;
            }

            logger.LogInformation("GetDeletedUserTypes returned {Count} user types", userTypes.Count);

            result.Result = userTypes;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<UserType, GetDeletedUserTypesResponse>> DeletedUserTypeSelector =
            userType => new GetDeletedUserTypesResponse(
                userType.Id,
                userType.Name,
                userType.Description,
                userType.ImageUrl,
                userType.SoftDeletedOn,
                userType.SoftDeletedBy);
        #endregion
    }
}
