using System.ComponentModel;

namespace PharmacyMS.Domain.Inventories.Enums
{
    public enum StockMovementTypeEnum
    {
        [Description("Purchase")]
        Purchase = 1,
        [Description("Sale")]
        Sale = 2,
        [Description("Sale Return")]
        SaleReturn = 3,
        [Description("Adjustment")]
        Adjustment = 4,
        [Description("Damaged")]
        Damaged = 5,
        [Description("Expired")]
        Expired = 6,
        [Description("Transfer In")]
        TransferIn = 7,
        [Description("Transfer Out")]
        TransferOut = 8
    }
}