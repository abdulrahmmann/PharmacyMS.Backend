using FluentValidation;

namespace PharmacyMS.Application.Features.Users.Common
{
    public sealed class BulkUserIdsValidator : AbstractValidator<BulkUserIdsRequest>
    {
        public const int MaxItems = 100;

        public BulkUserIdsValidator()
        {
            RuleFor(x => x.UserIds)
                .NotEmpty()
                .WithMessage("At least one user id is required.")
                .Must(ids => ids.Count <= MaxItems)
                .WithMessage($"You can process at most {MaxItems} users at once.");

            RuleForEach(x => x.UserIds)
                .GreaterThan(0)
                .WithMessage("User id must be greater than 0.");
        }
    }
}
