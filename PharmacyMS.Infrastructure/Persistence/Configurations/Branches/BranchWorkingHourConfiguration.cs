using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Branches.Entities;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Branches
{
    public class BranchWorkingHourConfiguration : IEntityTypeConfiguration<BranchWorkingHour>
    {
        public void Configure(EntityTypeBuilder<BranchWorkingHour> builder)
        {
            builder.HasOne(w => w.Branch)
                .WithMany(b => b.WorkingHours)
                .HasForeignKey(w => w.BranchId)
                .HasConstraintName("FK_BranchWorkingHours_Branches_BranchId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(w => new { w.BranchId, w.DayOfWeek }).IsUnique();
        }
    }
}
