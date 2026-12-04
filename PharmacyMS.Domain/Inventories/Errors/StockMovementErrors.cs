using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Inventories.Errors
{
    public static class StockMovementErrors
    {
        public static Error QuantityInvalid => Error.Validation("StockMovement.Quantity.Invalid", "Quantity change cannot be zero.");
        public static Error TypeInvalid => Error.Validation("StockMovement.Type.Invalid", "Stock movement type is invalid.");
        public static Error ReferenceNumberRequired => Error.Validation("StockMovement.ReferenceNumber.Required", "Reference number is required.");
        public static Error NotesRequired => Error.Validation("StockMovement.Notes.Required", "Notes are required for adjustments and damaged stock.");
        public static Error SupplierRequired => Error.Validation("StockMovement.Supplier.Required", "A supplier is required for purchase movements.");
        public static Error SupplierNotAllowed => Error.Validation("StockMovement.Supplier.NotAllowed", "A supplier is only allowed on purchase movements.");
        public static Error BatchExpired => Error.BusinessRule("StockMovement.BatchExpired", "Cannot sell or transfer stock from an expired batch.");
        public static Error NotFound => Error.NotFound("StockMovement.NotFound", "Stock movement was not found.");
    }
}
