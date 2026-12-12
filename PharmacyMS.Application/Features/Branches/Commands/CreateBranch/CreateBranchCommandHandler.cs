using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Branches.Entities;
using PharmacyMS.Domain.Branches.Enums;
using PharmacyMS.Domain.Branches.Errors;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Common.ValueObjects;

namespace PharmacyMS.Application.Features.Branches.Commands.CreateBranch
{
    public class CreateBranchCommandHandler(
        ICoreRepository<Branch> branchRepository,
        IBranchCacheService branchCacheService,
        IUnitOfWork unitOfWork,
        IValidator<CreateBranchRequest> validator,
        ILogger<CreateBranchCommandHandler> logger
        ) : ICommandHandler<CreateBranchCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(CreateBranchCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("CreateBranchCommandHandler is called with params: {@Request}", command.CreateBranchRequest);

            var request = command.CreateBranchRequest;

            var result = new ServiceOperationResult<int>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                var errorsMessage = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                logger.LogWarning("CreateBranch validation failed: {Errors}", errorsMessage);
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Branch.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var code = request.Code.Trim();
            var name = request.Name.Trim();
            var licenseNumber = request.LicenseNumber.Trim();

            var validationBusinessRules = await ValidateBusinessRulesAsync(code, name, licenseNumber, cancellationToken);

            if (validationBusinessRules.Count > 0)
            {
                logger.LogWarning("CreateBranch failed for Code: {CodeErrors}", string.Join(", ", validationBusinessRules.Select(e => e.Code)));
                result.AddErrors(validationBusinessRules);
                return result;
            }

            var branch = new Branch
            {
                Code = code,
                Name = name,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                LicenseNumber = licenseNumber,
                Status = BranchStatus.Active,

                Address = new Address(
                    request.Address.Country.Trim(),
                    request.Address.City.Trim(),
                    request.Address.Street.Trim(),
                    request.Address.Latitude,
                    request.Address.Longitude),

                ContactInfo = new ContactInfo(
                    request.ContactInfo.Phone.Trim(),
                    request.ContactInfo.Email.Trim()),

                WorkingHours = request.WorkingHours
                    .Select(h => new BranchWorkingHour
                    {
                        DayOfWeek = h.DayOfWeek,
                        IsClosed = h.IsClosed,
                        Open24Hours = h.Open24Hours,
                        OpeningTime = h.IsClosed || h.Open24Hours ? null : h.OpeningTime,
                        ClosingTime = h.IsClosed || h.Open24Hours ? null : h.ClosingTime
                    }).ToList()
            };

            await branchRepository.AddAsync(branch, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            await branchCacheService.RemoveLookupAsync(cancellationToken);
            await branchCacheService.RemoveAllAsync(cancellationToken);

            logger.LogInformation("Branch {BranchId} ({Code}) created", branch.Id, branch.Code);

            result.Result = branch.Id;

            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateBusinessRulesAsync(string code, string name, string licenseNumber, CancellationToken cancellationToken = default)
        {
            var errors = new List<Error>();

            if (await branchRepository.AnyAsync(b => b.Code == code, cancellationToken: cancellationToken))
                errors.Add(BranchErrors.CodeDuplicate);

            if (await branchRepository.AnyAsync(b => b.Name == name, cancellationToken: cancellationToken))
                errors.Add(BranchErrors.NameDuplicate);

            if (await branchRepository.AnyAsync(b => b.LicenseNumber == licenseNumber, includeSoftDeletion: true, cancellationToken: cancellationToken))
                errors.Add(BranchErrors.LicenseNumberDuplicate);

            return errors;
        }
        #endregion
    }
}