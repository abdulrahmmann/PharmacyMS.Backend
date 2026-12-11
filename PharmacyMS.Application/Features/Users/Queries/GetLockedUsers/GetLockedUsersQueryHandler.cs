using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.Users.Queries.GetLockedUsers
{
    public class GetLockedUsersQueryHandler(
        ICoreRepository<User> userRepository,
        IValidator<GetLockedUsersRequest> validator,
        ILogger<GetLockedUsersQueryHandler> logger
        ) : IQueryHandler<GetLockedUsersQuery, PagedResult<GetLockedUsersResponse>>
    {
        public async Task<ServiceOperationResult<PagedResult<GetLockedUsersResponse>>> Handle(GetLockedUsersQuery query, CancellationToken cancellationToken)
        {
            var request = query.GetLockedUsersRequest;

            logger.LogDebug("GetLockedUsersQueryHandler is called with {@Request}", request);

            var result = new ServiceOperationResult<PagedResult<GetLockedUsersResponse>>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("GetLockedUsers validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"User.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var users = await userRepository.GetPagedAsync(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                selector: LockedUsersSelector,
                options: new QueryOptions<User>
                {
                    AsTracking = false,
                    Predicate = BuildPredicate(request),
                    OrderBy = q => q.OrderByDescending(u => u.LockoutEnd).ThenBy(u => u.Id)
                },
                cancellationToken: cancellationToken
            );

            if (users.Data.Count == 0)
            {
                logger.LogInformation("GetLockedUsers returned no users for {@Request}", request);
                result.AddError(UserErrors.NoUsersFound);
                return result;
            }

            logger.LogInformation("GetLockedUsers returned {Count} of {TotalCount} users (page {PageNumber})",
                users.Data.Count, users.TotalCount, users.PageNumber);

            result.Result = users;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<User, GetLockedUsersResponse>> LockedUsersSelector =
            user => new GetLockedUsersResponse(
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
                user.LockoutEnd,
                user.LockoutEnd == DateTimeOffset.MaxValue,
                user.AccessFailedCount);

        private static Expression<Func<User, bool>> BuildPredicate(GetLockedUsersRequest request)
        {
            var now = DateTimeOffset.UtcNow;
            var searchKeyword = request.SearchKeyword?.Trim();
            var hasSearchKeyword = !string.IsNullOrWhiteSpace(searchKeyword);

            Expression<Func<User, bool>> predicate = user =>
                user.LockoutEnabled && user.LockoutEnd != null && user.LockoutEnd > now
                &&
                (request.BranchId == null || user.BranchId == request.BranchId)
                &&
                (request.IsActive == null ||
                    (request.IsActive == true ? user.ActivationOn != null : user.ActivationOn == null))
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
