using FluentValidation;

namespace PharmacyMS.Application.Features.Branches.Commands.ChangeBranchStatus
{
    public sealed class ChangeBranchStatusValidator : AbstractValidator<ChangeBranchStatusRequest>
    {
        public ChangeBranchStatusValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum();

            RuleFor(x => x.RowVersion)
                .NotEmpty();
        }
    }
}
