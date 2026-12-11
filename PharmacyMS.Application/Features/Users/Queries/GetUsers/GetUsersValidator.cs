using FluentValidation;
using PharmacyMS.Application.Common.Validators;

namespace PharmacyMS.Application.Features.Users.Queries.GetUsers
{
    public sealed class GetUsersValidator : PagedRequestValidator<GetUsersRequest>
    {
        public GetUsersValidator()
        {
            RuleFor(x => x.BranchId)
                .GreaterThan(0)
                .When(x => x.BranchId.HasValue);
        }
    }
}
