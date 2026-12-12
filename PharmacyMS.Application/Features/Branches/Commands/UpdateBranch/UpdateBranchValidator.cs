using FluentValidation;
using PharmacyMS.Application.Features.Branches.Commands.CreateBranch;
using PharmacyMS.Domain.Branches.Errors;

namespace PharmacyMS.Application.Features.Branches.Commands.UpdateBranch
{
    public sealed class UpdateBranchValidator : AbstractValidator<UpdateBranchRequest>
    {
        public UpdateBranchValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage(BranchErrors.CodeRequired.Message)
                .MaximumLength(20);

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(BranchErrors.NameRequired.Message)
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(500);

            RuleFor(x => x.LicenseNumber)
                .NotEmpty().WithMessage(BranchErrors.LicenseNumberRequired.Message)
                .MaximumLength(50);

            RuleFor(x => x.Address)
                .NotNull();

            When(x => x.Address is not null, () =>
            {
                RuleFor(x => x.Address.Country)
                    .NotEmpty().WithMessage(BranchErrors.CountryRequired.Message)
                    .MaximumLength(100);

                RuleFor(x => x.Address.City)
                    .NotEmpty().WithMessage(BranchErrors.CityRequired.Message)
                    .MaximumLength(100);

                RuleFor(x => x.Address.Street)
                    .NotEmpty().WithMessage(BranchErrors.StreetRequired.Message)
                    .MaximumLength(250);

                RuleFor(x => x.Address.Latitude)
                    .InclusiveBetween(-90m, 90m).WithMessage(BranchErrors.LatitudeInvalid.Message)
                    .When(x => x.Address.Latitude.HasValue);

                RuleFor(x => x.Address.Longitude)
                    .InclusiveBetween(-180m, 180m).WithMessage(BranchErrors.LongitudeInvalid.Message)
                    .When(x => x.Address.Longitude.HasValue);

                RuleFor(x => x.Address)
                    .Must(a => a.Latitude.HasValue == a.Longitude.HasValue)
                    .WithMessage(BranchErrors.CoordinatesIncomplete.Message);
            });

            RuleFor(x => x.ContactInfo)
                .NotNull();

            When(x => x.ContactInfo is not null, () =>
            {
                RuleFor(x => x.ContactInfo.Phone)
                    .NotEmpty().WithMessage(BranchErrors.PhoneRequired.Message)
                    .MaximumLength(20).WithMessage(BranchErrors.PhoneTooLong.Message)
                    .Matches(@"^\+?[0-9]+$").WithMessage(BranchErrors.PhoneInvalid.Message);

                RuleFor(x => x.ContactInfo.Email)
                    .NotEmpty()
                    .EmailAddress().WithMessage(BranchErrors.EmailInvalid.Message)
                    .MaximumLength(256);
            });

            RuleFor(x => x.WorkingHours)
                .NotEmpty().WithMessage(BranchErrors.WorkingHoursRequired.Message)
                .Must(hours => hours.Select(h => h.DayOfWeek).Distinct().Count() == hours.Count)
                .WithMessage(BranchErrors.WorkingDayDuplicated.Message)
                .When(x => x.WorkingHours is not null);

            RuleForEach(x => x.WorkingHours)
                .SetValidator(new CreateBranchWorkingHourValidator());

            RuleFor(x => x.RowVersion)
                .NotEmpty();
        }
    }
}
