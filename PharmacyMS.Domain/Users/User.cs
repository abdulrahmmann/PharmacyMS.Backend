using Microsoft.AspNetCore.Identity;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Common.ValueObjects;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Enums;

namespace PharmacyMS.Domain.Users
{
    public class User : IdentityUser<int>, IEntity, ICreationEntity, IModificationEntity, ISoftDeletionEntity, IActivationEntity, ILockoutEntity
    {
        public string FullName { get; set; } = null!;
        public GenderEnum Gender { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public DateOnly HireDate { get; set; }
        public DateOnly? TerminationDate { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string NationalId { get; set; } = null!;
        public Address Address { get; set; } = null!;

        public int UserTypeId { get; set; }
        public UserType UserType { get; set; } = null!;

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTimeOffset? SoftDeletedOn { get; set; }
        public string? SoftDeletedBy { get; set; }
        public DateTimeOffset? ActivationOn { get; set; }
        public string? ActivationBy { get; set; }
    }
}
