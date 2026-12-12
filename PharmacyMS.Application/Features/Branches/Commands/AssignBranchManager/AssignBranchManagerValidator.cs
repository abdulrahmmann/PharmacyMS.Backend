using FluentValidation;

namespace PharmacyMS.Application.Features.Branches.Commands.AssignBranchManager
{
    public sealed class AssignBranchManagerValidator : AbstractValidator<AssignBranchManagerRequest>
    {
        public AssignBranchManagerValidator()
        {
            RuleFor(x => x.ManagerUserId)
                .GreaterThan(0);

            RuleFor(x => x.RowVersion)
                .NotEmpty();
        }
    }
}
