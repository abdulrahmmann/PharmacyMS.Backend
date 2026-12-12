using FluentValidation;
using PharmacyMS.Domain.Branches.Errors;

namespace PharmacyMS.Application.Features.Branches.Commands.CreateBranch
{
    public sealed class CreateBranchWorkingHourValidator : AbstractValidator<CreateBranchWorkingHourRequest>
    {
        public CreateBranchWorkingHourValidator()
        {
            RuleFor(x => x.DayOfWeek)
                .IsInEnum();

            RuleFor(x => x)
                .Must(x => !(x.IsClosed && x.Open24Hours))
                .WithMessage(BranchErrors.ClosedAnd24Hours.Message);

            When(x => x.IsClosed, () =>
            {
                RuleFor(x => x)
                    .Must(x => x.OpeningTime is null && x.ClosingTime is null)
                    .WithMessage(BranchErrors.TimesNotAllowedWhenClosed.Message);
            });

            When(x => x.Open24Hours, () =>
            {
                RuleFor(x => x)
                    .Must(x => x.OpeningTime is null && x.ClosingTime is null)
                    .WithMessage(BranchErrors.TimesNotAllowedWhen24Hours.Message);
            });

            When(x => !x.IsClosed && !x.Open24Hours, () =>
            {
                RuleFor(x => x.OpeningTime)
                    .NotNull()
                    .WithMessage(BranchErrors.OpeningTimeRequired.Message);

                RuleFor(x => x.ClosingTime)
                    .NotNull()
                    .WithMessage(BranchErrors.ClosingTimeRequired.Message);

                RuleFor(x => x)
                    .Must(x => x.OpeningTime != x.ClosingTime)
                    .When(x => x.OpeningTime.HasValue && x.ClosingTime.HasValue)
                    .WithMessage(BranchErrors.OpeningEqualsClosing.Message);
            });
        }
    }
}
