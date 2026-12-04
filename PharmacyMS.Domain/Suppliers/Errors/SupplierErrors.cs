using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Suppliers.Errors
{
    public static class SupplierErrors
    {
        public static Error NameRequired => Error.Validation("Supplier.Name.Required", "Supplier name is required.");
        public static Error AddressRequired => Error.Validation("Supplier.Address.Required", "Supplier address is required.");
        public static Error ContactInfoRequired => Error.Validation("Supplier.ContactInfo.Required", "Supplier contact info is required.");
        public static Error NotFound => Error.NotFound("Supplier.NotFound", "Supplier was not found.");
        public static Error NameDuplicate => Error.Conflict("Supplier.Name.Duplicate", "A supplier with this name already exists.");
        public static Error TaxNumberDuplicate => Error.Conflict("Supplier.TaxNumber.Duplicate", "A supplier with this tax number already exists.");
        public static Error Inactive => Error.BusinessRule("Supplier.Inactive", "Cannot purchase from an inactive supplier.");
        public static Error InUse => Error.Conflict("Supplier.InUse", "Cannot delete a supplier that has purchases or batches.");
    }
}