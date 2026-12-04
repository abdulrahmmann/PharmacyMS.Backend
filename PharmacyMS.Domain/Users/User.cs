using Microsoft.AspNetCore.Identity;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Enums;

namespace PharmacyMS.Domain.Users
{
    public class User : IdentityUser<int>, ICreationEntity, IModificationEntity, ISoftDeletionEntity, IActivationEntity
    {
        public string FullName { get; set; } = null!;
        public GenderEnum Gender { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public DateTimeOffset? LastLoginAt { get; set; }

        public int UserTypeId { get; set; }
        public UserType UserType { get; set; } = null!;

        public int? BranchId { get; set; }
        public Branch? Branch { get; set; }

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
