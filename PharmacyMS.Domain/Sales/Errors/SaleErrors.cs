using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Sales.Errors
{
    public static class SaleErrors
    {
        public static Error ItemsRequired => Error.Validation("Sale.Items.Required", "A sale must have at least one item.");
        public static Error QuantityInvalid => Error.Validation("Sale.Quantity.Invalid", "Quantity must be greater than zero.");
        public static Error NotFound => Error.NotFound("Sale.NotFound", "Sale was not found.");
        public static Error AlreadyVoided => Error.BusinessRule("Sale.AlreadyVoided", "This sale is already voided.");
        public static Error VoidReasonRequired => Error.Validation("Sale.VoidReason.Required", "A reason is required to void a sale.");
        public static Error PackagingInactive => Error.BusinessRule("Sale.Packaging.Inactive", "This packaging is no longer sold.");
        public static Error PrescriptionRequired => Error.BusinessRule("Sale.Prescription.Required", "This medicine requires a prescription.");
    }
}
