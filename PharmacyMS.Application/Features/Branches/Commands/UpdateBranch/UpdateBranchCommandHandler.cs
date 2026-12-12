using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.Branches.Common;
using PharmacyMS.Application.Features.Users.Common;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Branches.Entities;
using PharmacyMS.Domain.Branches.Errors;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Common.ValueObjects;
using PharmacyMS.Domain.Users;

namespace PharmacyMS.Application.Features.Branches.Commands.UpdateBranch
{
    public class UpdateBranchCommandHandler(
        ICoreRepository<Branch> branchRepository,
        ICoreRepository<User> userRepository,
        IBranchCacheService branchCacheService,
        IUserCacheService userCacheService,
        IUnitOfWork unitOfWork,
        IValidator<UpdateBranchRequest> validator,
        ILogger<UpdateBranchCommandHandler> logger
        ) : ICommandHandler<UpdateBranchCommand, BranchRowVersionResponse>
    {
        public async Task<ServiceOperationResult<BranchRowVersionResponse>> Handle(UpdateBranchCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("UpdateBranchCommandHandler is called with params BranchId: {BranchId}, {@Request}", command.BranchId, command.UpdateBranchRequest);

            var request = command.UpdateBranchRequest;

            var result = new ServiceOperationResult<BranchRowVersionResponse>();

            if (command.BranchId <= 0)
            {
                logger.LogWarning("UpdateBranch validation failed: invalid BranchId {BranchId}", command.BranchId);
                result.AddError(Error.Validation("Branch.Id", "Branch id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                var errorsMessage = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                logger.LogWarning("UpdateBranch validation failed for BranchId {BranchId}: {Errors}", command.BranchId, errorsMessage);
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Branch.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var branch = await branchRepository.GetSingleAsync(
                options: new QueryOptions<Branch>
                {
                    AsTracking = true,
                    Include = b => b.Include(w => w.WorkingHours),
                    Predicate = b => b.Id == command.BranchId
                },
                cancellationToken: cancellationToken
            );

            if (branch is null)
            {
                logger.LogWarning("UpdateBranch failed: branch {BranchId} not found", command.BranchId);
                result.AddError(BranchErrors.NotFound);
                return result;
            }

            if (branch.RowVersion is null || !branch.RowVersion.SequenceEqual(request.RowVersion))
            {
                logger.LogWarning("UpdateBranch failed: branch {BranchId} row version mismatch", command.BranchId);
                result.AddError(BranchErrors.ConcurrencyConflict);
                return result;
            }

            var code = request.Code.Trim();
            var name = request.Name.Trim();
            var licenseNumber = request.LicenseNumber.Trim();

            var nameChanged = !string.Equals(branch.Name, name, StringComparison.Ordinal);

            var validateBusinessRules = await ValidateBusinessRulesAsync(command.BranchId, code, name, licenseNumber, cancellationToken);

            if (validateBusinessRules.Count > 0)
            {
                logger.LogWarning("UpdateBranch failed for BranchId {BranchId}: {ErrorCodes}", branch.Id, string.Join(", ", validateBusinessRules.Select(e => e.Code)));
                result.AddErrors(validateBusinessRules);
                return result;
            }

            branch.Code = code;
            branch.Name = name;
            branch.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            branch.LicenseNumber = licenseNumber;

            branch.Address = new Address(
                request.Address.Country.Trim(),
                request.Address.City.Trim(),
                request.Address.Street.Trim(),
                request.Address.Latitude,
                request.Address.Longitude);

            branch.ContactInfo = new ContactInfo(
                request.ContactInfo.Phone.Trim(),
                request.ContactInfo.Email.Trim());

            SyncWorkingHours(branch, request.WorkingHours);

            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                logger.LogWarning("UpdateBranch failed: branch {BranchId} was modified concurrently", branch.Id);
                result.AddError(BranchErrors.ConcurrencyConflict);
                return result;
            }

            await branchCacheService.RemoveAsync(branch.Id, cancellationToken);
            await branchCacheService.RemoveLookupAsync(cancellationToken);
            await branchCacheService.RemoveAllAsync(cancellationToken);

            if (nameChanged)
                await InvalidateUsersOfBranchAsync(branch.Id, cancellationToken);

            logger.LogInformation("Branch {BranchId} ({Code}) updated", branch.Id, branch.Code);

            result.Result = new BranchRowVersionResponse(branch.Id, branch.RowVersion);

            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateBusinessRulesAsync(int branchId, string code, string name, string licenseNumber, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            if (await branchRepository.AnyAsync(b => b.Code == code && b.Id != branchId, cancellationToken: cancellationToken))
                errors.Add(BranchErrors.CodeDuplicate);

            if (await branchRepository.AnyAsync(b => b.Name == name && b.Id != branchId, cancellationToken: cancellationToken))
                errors.Add(BranchErrors.NameDuplicate);

            if (await branchRepository.AnyAsync(b => b.LicenseNumber == licenseNumber && b.Id != branchId, includeSoftDeletion: true, cancellationToken: cancellationToken))
                errors.Add(BranchErrors.LicenseNumberDuplicate);

            return errors;
        }

        private void SyncWorkingHours(Branch branch, IReadOnlyCollection<BranchWorkingHourRequest> requests)
        {
            var requestedDays = requests.ToDictionary(w => w.DayOfWeek);

            var removedRequestedDays = branch.WorkingHours.Where(w => !requestedDays.ContainsKey(w.DayOfWeek)).ToList();

            foreach (var item in removedRequestedDays)
            {
                branch.WorkingHours.Remove(item);
            }

            foreach (var item in requests)
            {
                var hour = branch.WorkingHours.FirstOrDefault(w => w.DayOfWeek == item.DayOfWeek);

                if (hour is null)
                {
                    hour = new BranchWorkingHour { DayOfWeek = item.DayOfWeek };
                    branch.WorkingHours.Add(hour);
                }

                hour.IsClosed = item.IsClosed;
                hour.Open24Hours = item.Open24Hours;
                hour.OpeningTime = item.IsClosed || item.Open24Hours ? null : item.OpeningTime;
                hour.ClosingTime = item.IsClosed || item.Open24Hours ? null : item.ClosingTime;
            }
        }

        private async Task InvalidateUsersOfBranchAsync(int branchId, CancellationToken cancellationToken)
        {
            var connectedUserIds = (await userRepository.GetListAsync(
                options: new QueryOptions<User>
                {
                    Predicate = u => u.BranchId == branchId
                },
                selector: u => u.Id,
                cancellationToken: cancellationToken
            )).ToHashSet();

            if (connectedUserIds.Count <= 0) return;

            await userCacheService.InvalidateUsersAsync(connectedUserIds, [branchId], cancellationToken);

            logger.LogInformation("Cleared {Count} cached users after renaming branch {BranchId}", connectedUserIds.Count, branchId);
        }
        #endregion
    }
}