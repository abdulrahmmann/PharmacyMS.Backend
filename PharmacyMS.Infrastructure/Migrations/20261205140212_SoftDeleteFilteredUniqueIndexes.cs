using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmacyMS.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261205140212_SoftDeleteFilteredUniqueIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_UserTypes_Name",
            table: "UserTypes");

        migrationBuilder.DropIndex(
            name: "IX_Suppliers_Name",
            table: "Suppliers");

        migrationBuilder.DropIndex(
            name: "IX_MedicineUnits_Name",
            table: "MedicineUnits");

        migrationBuilder.DropIndex(
            name: "IX_MedicineTypes_Name",
            table: "MedicineTypes");

        migrationBuilder.DropIndex(
            name: "IX_Medicines_Sku",
            table: "Medicines");

        migrationBuilder.DropIndex(
            name: "IX_MedicineCategories_Name",
            table: "MedicineCategories");

        migrationBuilder.DropIndex(
            name: "IX_MedicineBrands_Name",
            table: "MedicineBrands");

        migrationBuilder.DropIndex(
            name: "IX_Manufacturers_Name",
            table: "Manufacturers");

        migrationBuilder.DropIndex(
            name: "IX_Ingredients_Name",
            table: "Ingredients");

        migrationBuilder.DropIndex(
            name: "IX_DosageForms_Name",
            table: "DosageForms");

        migrationBuilder.DropIndex(
            name: "IX_Branches_Code",
            table: "Branches");

        migrationBuilder.DropIndex(
            name: "IX_Branches_Name",
            table: "Branches");

        migrationBuilder.CreateIndex(
            name: "IX_UserTypes_Name",
            table: "UserTypes",
            column: "Name",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Suppliers_Name",
            table: "Suppliers",
            column: "Name",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_MedicineUnits_Name",
            table: "MedicineUnits",
            column: "Name",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_MedicineTypes_Name",
            table: "MedicineTypes",
            column: "Name",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Medicines_Sku",
            table: "Medicines",
            column: "Sku",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_MedicineCategories_Name",
            table: "MedicineCategories",
            column: "Name",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_MedicineBrands_Name",
            table: "MedicineBrands",
            column: "Name",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Manufacturers_Name",
            table: "Manufacturers",
            column: "Name",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Ingredients_Name",
            table: "Ingredients",
            column: "Name",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_DosageForms_Name",
            table: "DosageForms",
            column: "Name",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Branches_Code",
            table: "Branches",
            column: "Code",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Branches_Name",
            table: "Branches",
            column: "Name",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_UserTypes_Name",
            table: "UserTypes");

        migrationBuilder.DropIndex(
            name: "IX_Suppliers_Name",
            table: "Suppliers");

        migrationBuilder.DropIndex(
            name: "IX_MedicineUnits_Name",
            table: "MedicineUnits");

        migrationBuilder.DropIndex(
            name: "IX_MedicineTypes_Name",
            table: "MedicineTypes");

        migrationBuilder.DropIndex(
            name: "IX_Medicines_Sku",
            table: "Medicines");

        migrationBuilder.DropIndex(
            name: "IX_MedicineCategories_Name",
            table: "MedicineCategories");

        migrationBuilder.DropIndex(
            name: "IX_MedicineBrands_Name",
            table: "MedicineBrands");

        migrationBuilder.DropIndex(
            name: "IX_Manufacturers_Name",
            table: "Manufacturers");

        migrationBuilder.DropIndex(
            name: "IX_Ingredients_Name",
            table: "Ingredients");

        migrationBuilder.DropIndex(
            name: "IX_DosageForms_Name",
            table: "DosageForms");

        migrationBuilder.DropIndex(
            name: "IX_Branches_Code",
            table: "Branches");

        migrationBuilder.DropIndex(
            name: "IX_Branches_Name",
            table: "Branches");

        migrationBuilder.CreateIndex(
            name: "IX_UserTypes_Name",
            table: "UserTypes",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Suppliers_Name",
            table: "Suppliers",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicineUnits_Name",
            table: "MedicineUnits",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicineTypes_Name",
            table: "MedicineTypes",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Medicines_Sku",
            table: "Medicines",
            column: "Sku",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicineCategories_Name",
            table: "MedicineCategories",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicineBrands_Name",
            table: "MedicineBrands",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Manufacturers_Name",
            table: "Manufacturers",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Ingredients_Name",
            table: "Ingredients",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_DosageForms_Name",
            table: "DosageForms",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Branches_Code",
            table: "Branches",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Branches_Name",
            table: "Branches",
            column: "Name",
            unique: true);
    }
}
