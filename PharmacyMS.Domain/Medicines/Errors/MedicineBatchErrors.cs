using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class MedicineBatchErrors
    {
        public static Error BatchNumberRequired => Error.Validation("MedicineBatch.BatchNumber.Required", "Batch number is required.");
        public static Error CostInvalid => Error.Validation("MedicineBatch.Cost.Invalid", "Batch cost must be greater than zero.");
        public static Error ExpiryBeforeManufacture => Error.Validation("MedicineBatch.ExpiryBeforeManufacture", "Expiry date must be after the manufacture date.");
        public static Error AlreadyExpired => Error.BusinessRule("MedicineBatch.AlreadyExpired", "Cannot add a batch that is already expired.");

        public static Error NotFound => Error.NotFound("MedicineBatch.NotFound", "Batch was not found.");
        public static Error BatchNumberDuplicate => Error.Conflict("MedicineBatch.BatchNumber.Duplicate", "This medicine already has a batch with this number.");
    }
}
