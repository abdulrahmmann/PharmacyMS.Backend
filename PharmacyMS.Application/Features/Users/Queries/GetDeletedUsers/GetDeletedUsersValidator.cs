using FluentValidation;
using PharmacyMS.Application.Common.Validators;

namespace PharmacyMS.Application.Features.Users.Queries.GetDeletedUsers
{
    public sealed class GetDeletedUsersValidator : PagedRequestValidator<GetDeletedUsersRequest>
    {
        public GetDeletedUsersValidator()
        {
            RuleFor(x => x.BranchId)
                .GreaterThan(0)
                .When(x => x.BranchId.HasValue);
        }
    }
}
