using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Roles.Queries.GetRoles
{
    public sealed class GetRolesQueryHandler(
        RoleManager<IdentityRole<int>> roleManager,
        UserManager<User> userManager,
        IValidator<GetRolesRequest> validator,
        ILogger<GetRolesQueryHandler> logger
        ) : IQueryHandler<GetRolesQuery, PagedResult<GetRolesResponse>>
    {
        public async Task<ServiceOperationResult<PagedResult<GetRolesResponse>>> Handle(GetRolesQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetRolesQueryHandler is called with params: {@Request}", query.GetRolesRequest);

            var request = query.GetRolesRequest;

            var result = new ServiceOperationResult<PagedResult<GetRolesResponse>>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("GetRoles validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Role.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var searchedKeyword = request.SearchKeyword?.Trim();
            var hasSearchedKeyword = !string.IsNullOrEmpty(searchedKeyword);

            var rolesQuery = roleManager.Roles.AsNoTracking().Where(r => !hasSearchedKeyword || r.Name!.Contains(searchedKeyword!));

            var totalCount = await rolesQuery.CountAsync(cancellationToken);

            var pagedRoles = await rolesQuery
                .OrderBy(r => r.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(r => new { r.Id, Name = r.Name! })
                .ToListAsync(cancellationToken);

            var roles = new List<GetRolesResponse>(pagedRoles.Count);

            foreach (var role in pagedRoles)
            {
                var usersInRole = await userManager.GetUsersInRoleAsync(role.Name);
                roles.Add(new GetRolesResponse(role.Id, role.Name, usersInRole.Count));
            }

            if (roles.Count <= 0)
            {
                logger.LogInformation("GetRoles returned no roles for {@Request}", request);
                result.AddError(RoleErrors.NoRolesFound);
                return result;
            }

            logger.LogInformation("GetRoles returned {Count} of {TotalCount} roles (page {PageNumber})", roles.Count, totalCount, request.PageNumber);

            result.Result = new PagedResult<GetRolesResponse>
            {
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Data = roles
            };
            return result;
        }
    }
}
