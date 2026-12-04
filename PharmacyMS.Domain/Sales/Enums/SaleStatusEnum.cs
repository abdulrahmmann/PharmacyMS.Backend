using System.ComponentModel;

namespace PharmacyMS.Domain.Sales.Enums
{
    public enum SaleStatusEnum
    {
        [Description("Completed")]
        Completed = 2,
        [Description("Voided")]
        Voided = 3
    }
}