using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class MedicineBarcodeErrors
    {
        public static Error BarcodeRequired => Error.Validation("MedicineBarcode.Barcode.Required", "Barcode is required.");
        public static Error BarcodeDuplicate => Error.Conflict("MedicineBarcode.Barcode.Duplicate", "This barcode is already assigned to another product.");
        public static Error NotFound => Error.NotFound("MedicineBarcode.NotFound", "No product matches this barcode.");
    }
}
