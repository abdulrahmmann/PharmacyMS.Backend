using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class DosageFormErrors
    {
        public static Error NameRequired => Error.Validation("DosageForm.Name.Required", "Dosage form name is required.");
        public static Error NotFound => Error.NotFound("DosageForm.NotFound", "Dosage form was not found.");
        public static Error NoDosageFormsFound => Error.NoContent("DosageForm.NoDosageFormsFound", "No dosage forms found.");
        public static Error NameDuplicate => Error.Conflict("DosageForm.Name.Duplicate", "A dosage form with this name already exists.");
        public static Error InUse => Error.Conflict("DosageForm.InUse", "Cannot delete a dosage form that has medicines.");
    }
}
