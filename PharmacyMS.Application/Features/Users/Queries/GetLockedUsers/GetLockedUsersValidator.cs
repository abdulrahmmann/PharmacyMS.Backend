using FluentValidation;
using PharmacyMS.Application.Common.Validators;

namespace PharmacyMS.Application.Features.Users.Queries.GetLockedUsers
{
    public sealed class GetLockedUsersValidator : PagedRequestValidator<GetLockedUsersRequest>
    {
        public GetLockedUsersValidator()
        {
            RuleFor(x => x.BranchId)
                .GreaterThan(0)
                .When(x => x.BranchId.HasValue);
        }
    }
}
