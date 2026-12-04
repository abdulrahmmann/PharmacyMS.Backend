using System.ComponentModel;

namespace PharmacyMS.Domain.Medicines.Enums
{
    public enum ExpiryStatusEnum
    {
        [Description("Valid")]
        Valid = 1,
        [Description("Expiring Soon")]
        ExpiringSoon = 2,
        [Description("Expired")]
        Expired = 3
    }
}