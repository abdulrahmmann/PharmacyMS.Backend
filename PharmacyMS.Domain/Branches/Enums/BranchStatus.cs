using System.ComponentModel;

namespace PharmacyMS.Domain.Branches.Enums
{
    public enum BranchStatus
    {
        [Description("Active")]
        Active = 1,

        [Description("Inactive")]
        Inactive = 2,

        [Description("Temporarily Closed")]
        TemporarilyClosed = 3
    }
}