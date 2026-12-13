namespace PharmacyMS.Infrastructure.Caching.Medicines
{
    public static class MedicineCacheKeys
    {
        private const string Prefix = "medicines";
        public const string AllMedicinesKey = $"{Prefix}:all";
        public static string MedicineByIdKey(int medicineId) => $"{Prefix}:{medicineId}";
        public const string LookupKey = $"{Prefix}:lookup";
    }
}