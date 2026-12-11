using FluentValidation;
using PharmacyMS.Application.Common.Models;

namespace PharmacyMS.Application.Common.Validators
{
    public abstract class PagedRequestValidator<TRequest> : AbstractValidator<TRequest>
        where TRequest : PagedRequest
    {
        protected PagedRequestValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100);

            RuleFor(x => x.SearchKeyword)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.SearchKeyword));
        }
    }
}