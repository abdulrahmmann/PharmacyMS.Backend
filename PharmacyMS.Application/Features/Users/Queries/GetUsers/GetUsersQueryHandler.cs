using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.Users.Queries.GetUsers
{
    public class GetUsersQueryHandler(
        ICoreRepository<User> userRepository,
        IValidator<GetUsersRequest> validator,
        ILogger<GetUsersQueryHandler> logger
        ) : IQueryHandler<GetUsersQuery, PagedResult<GetUsersResponse>>
    {
        public async Task<ServiceOperationResult<PagedResult<GetUsersResponse>>> Handle(GetUsersQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetUsersQueryHandler is called with {@Request}", query.GetUsersRequest);

            var request = query.GetUsersRequest;

            var result = new ServiceOperationResult<PagedResult<GetUsersResponse>>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("GetUsers validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"User.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var users = await userRepository.GetPagedAsync(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                cancellationToken: cancellationToken,
                selector: BuildUsersSelector,
                options: new QueryOptions<User>
                {
                    AsTracking = false,
                    IncludeSoftDeletion = false,
                    Predicate = BuildPredicate(request),
                    OrderBy = user => user.OrderBy(u => u.FullName).ThenByDescending(u => u.HireDate),
                    Include = user => user.Include(u => u.Branch).Include(u => u.UserType)
                }
             );

            if (users.Data.Count <= 0)
            {
                logger.LogInformation("GetUsers returned no users for {@Request}", request);
                result.AddError(UserErrors.NoUsersFound);
                return result;
            }

            logger.LogInformation("GetUsers of BranchId {BranchId} returned {Count} of {TotalCount} users (page {PageNumber})",
                request.BranchId, users.Data.Count, users.TotalCount, users.PageNumber);

            result.Result = users;
            return result;

        }

        #region Private Methods
        private static readonly Expression<Func<User, GetUsersResponse>> BuildUsersSelector =
            user => new GetUsersResponse(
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
                user.ActivationOn != null);

        private static Expression<Func<User, bool>> BuildPredicate(GetUsersRequest request)
        {
            var searchKeyword = request.SearchKeyword?.Trim();
            var hasSearchKeyword = !string.IsNullOrWhiteSpace(searchKeyword);

            Expression<Func<User, bool>> predicate = user =>
                 (request.BranchId == null || user.BranchId == request.BranchId) &&
                 (request.IsActive == null || (request.IsActive == true ? user.ActivationOn != null : user.ActivationOn == null))
                 && (!hasSearchKeyword ||
                 user.FullName.Contains(searchKeyword!) ||
                 user.NationalId.Contains(searchKeyword!) ||
                 user.Branch.Name.Contains(searchKeyword!) ||
                 user.UserType.Name.Contains(searchKeyword!) ||
                 (user.Email != null && user.Email.Contains(searchKeyword!)) ||
                 (user.PhoneNumber != null && user.PhoneNumber.Contains(searchKeyword!)));

            return predicate;
        }
        #endregion
    }
}