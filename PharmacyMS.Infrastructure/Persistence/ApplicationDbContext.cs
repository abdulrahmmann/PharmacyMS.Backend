using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Branches.Entities;
using PharmacyMS.Domain.Common.ValueObjects;
using PharmacyMS.Domain.Inventories;
using PharmacyMS.Domain.Inventories.Entities;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Sales;
using PharmacyMS.Domain.Sales.Entities;
using PharmacyMS.Domain.Suppliers;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Entities;

namespace PharmacyMS.Infrastructure.Persistence
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<User, IdentityRole<int>, int>(options)
    {
        #region Branche
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<BranchWorkingHour> BranchWorkingHours => Set<BranchWorkingHour>();
        #endregion

        #region Medicine
        public DbSet<Medicine> Medicines => Set<Medicine>();
        public DbSet<MedicineCategory> MedicineCategories => Set<MedicineCategory>();
        public DbSet<MedicineType> MedicineTypes => Set<MedicineType>();
        public DbSet<MedicineBrand> MedicineBrands => Set<MedicineBrand>();
        public DbSet<MedicineUnit> MedicineUnits => Set<MedicineUnit>();
        public DbSet<DosageForm> DosageForms => Set<DosageForm>();
        public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
        public DbSet<Ingredient> Ingredients => Set<Ingredient>();
        public DbSet<MedicineIngredient> MedicineIngredients => Set<MedicineIngredient>();
        public DbSet<MedicinePackaging> MedicinePackagings => Set<MedicinePackaging>();
        public DbSet<MedicineBarcode> MedicineBarcodes => Set<MedicineBarcode>();
        public DbSet<MedicineBatch> MedicineBatches => Set<MedicineBatch>();
        #endregion

        #region Supplier
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        #endregion

        #region Inventory
        public DbSet<Inventory> Inventories => Set<Inventory>();
        public DbSet<StockMovement> StockMovements => Set<StockMovement>();
        #endregion

        #region Sale
        public DbSet<Sale> Sales => Set<Sale>();
        public DbSet<SaleItem> SaleItems => Set<SaleItem>();
        #endregion

        #region Users
        public DbSet<UserType> UserTypes => Set<UserType>();
        #endregion

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.ComplexProperties<Address>();
            configurationBuilder.ComplexProperties<ContactInfo>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}