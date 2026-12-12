using FluentValidation;

namespace PharmacyMS.Application.Features.Branches.Commands.UnassignBranchManager
{
    public sealed class UnassignBranchManagerValidator : AbstractValidator<UnassignBranchManagerRequest>
    {
        public UnassignBranchManagerValidator()
        {
            RuleFor(x => x.RowVersion)
                .NotEmpty();
        }
    }
}
