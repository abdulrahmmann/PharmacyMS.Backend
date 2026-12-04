using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Inventories.Errors
{
    public static class InventoryErrors
    {
        public static Error QuantityInvalid => Error.Validation("Inventory.Quantity.Invalid", "Quantity on hand cannot be negative.");
        public static Error NotFound => Error.NotFound("Inventory.NotFound", "Inventory record was not found.");
        public static Error NotFoundForBatch(int branchId, int batchId) => Error.NotFound("Inventory.NotFoundForBatch", $"Branch {branchId} has no stock record for batch {batchId}.");
        public static Error AlreadyExists => Error.Conflict("Inventory.AlreadyExists", "This branch already has a stock record for this batch.");
        public static Error InsufficientStock(int available, int requested) => Error.BusinessRule("Inventory.InsufficientStock", $"Insufficient stock. Available: {available}, requested: {requested}.");
        public static Error ConcurrencyConflict => Error.Conflict("Inventory.ConcurrencyConflict", "The stock was changed by another operation. Please retry.");
    }
}
