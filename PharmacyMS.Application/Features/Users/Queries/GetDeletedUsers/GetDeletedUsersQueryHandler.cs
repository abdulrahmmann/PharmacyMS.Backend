using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.Users.Queries.GetDeletedUsers
{
    public class GetDeletedUsersQueryHandler(
        ICoreRepository<User> userRepository,
        IValidator<GetDeletedUsersRequest> validator,
        ILogger<GetDeletedUsersQueryHandler> logger
        ) : IQueryHandler<GetDeletedUsersQuery, PagedResult<GetDeletedUsersResponse>>
    {
        public async Task<ServiceOperationResult<PagedResult<GetDeletedUsersResponse>>> Handle(GetDeletedUsersQuery query, CancellationToken cancellationToken)
        {
            var request = query.GetDeletedUsersRequest;

            logger.LogDebug("GetDeletedUsersQueryHandler is called with {@Request}", request);

            var result = new ServiceOperationResult<PagedResult<GetDeletedUsersResponse>>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("GetDeletedUsers validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"User.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var users = await userRepository.GetPagedAsync(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                selector: DeletedUsersSelector,
                options: new QueryOptions<User>
                {
                    AsTracking = false,
                    IncludeSoftDeletion = true,
                    Predicate = BuildPredicate(request),
                    OrderBy = q => q.OrderByDescending(u => u.SoftDeletedOn).ThenBy(u => u.FullName)
                },
                cancellationToken: cancellationToken
            );

            if (users.Data.Count == 0)
            {
                logger.LogInformation("GetDeletedUsers returned no users for {@Request}", request);
                result.AddError(UserErrors.NoUsersFound);
                return result;
            }

            logger.LogInformation("GetDeletedUsers returned {Count} of {TotalCount} users (page {PageNumber})",
                users.Data.Count, users.TotalCount, users.PageNumber);

            result.Result = users;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<User, GetDeletedUsersResponse>> DeletedUsersSelector =
            user => new GetDeletedUsersResponse(
                user.Id,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.Gender,
                user.HireDate,
                user.ProfileImageUrl,
                user.UserTypeId,
                user.UserType.Name,
                user.BranchId,
                user.Branch.Name,
                user.ActivationOn != null,
                user.SoftDeletedOn,
                user.SoftDeletedBy);

        private static Expression<Func<User, bool>> BuildPredicate(GetDeletedUsersRequest request)
        {
            var searchKeyword = request.SearchKeyword?.Trim();
            var hasSearchKeyword = !string.IsNullOrWhiteSpace(searchKeyword);

            Expression<Func<User, bool>> predicate = user =>
                user.SoftDeletedOn != null
                &&
                (request.BranchId == null || user.BranchId == request.BranchId)
                &&
                (!hasSearchKeyword ||
                    user.FullName.Contains(searchKeyword!) ||
                    user.NationalId.Contains(searchKeyword!) ||
                    (user.Email != null && user.Email.Contains(searchKeyword!)) ||
                    (user.PhoneNumber != null && user.PhoneNumber.Contains(searchKeyword!)));

            return predicate;
        }
        #endregion
    }
}
