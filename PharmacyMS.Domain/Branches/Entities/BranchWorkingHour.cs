using PharmacyMS.Domain.Common.Bases;

namespace PharmacyMS.Domain.Branches.Entities
{
    public class BranchWorkingHour : BaseEntity
    {
        public int BranchId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public bool IsClosed { get; set; }
        public bool Open24Hours { get; set; }
        public TimeOnly? OpeningTime { get; set; }
        public TimeOnly? ClosingTime { get; set; }

        public Branch Branch { get; set; } = null!;
    }
}