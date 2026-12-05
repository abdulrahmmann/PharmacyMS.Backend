using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmacyMS.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261205103022_InitialCreat : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DosageForms",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ActivationOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ActivationBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DosageForms", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Ingredients",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ingredients", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Manufacturers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ActivationOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ActivationBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Address_City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Address_Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Address_Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                Address_Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                Address_Street = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                ContactInfo_Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                ContactInfo_Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Manufacturers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MedicineBrands",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ActivationOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ActivationBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MedicineBrands", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MedicineCategories",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ActivationOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ActivationBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MedicineCategories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MedicineTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ActivationOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ActivationBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MedicineTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MedicineUnits",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ActivationOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ActivationBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MedicineUnits", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Suppliers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ContactPerson = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                TaxNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ActivationOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ActivationBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Address_City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Address_Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Address_Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                Address_Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                Address_Street = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                ContactInfo_Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                ContactInfo_Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Suppliers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UserTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<int>(type: "int", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Medicines",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ScientificName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                Sku = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                RequiresPrescription = table.Column<bool>(type: "bit", nullable: false),
                ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                MedicineCategoryId = table.Column<int>(type: "int", nullable: false),
                MedicineTypeId = table.Column<int>(type: "int", nullable: false),
                MedicineBrandId = table.Column<int>(type: "int", nullable: true),
                BaseUnitId = table.Column<int>(type: "int", nullable: false),
                DosageFormId = table.Column<int>(type: "int", nullable: false),
                ManufacturerId = table.Column<int>(type: "int", nullable: false),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ActivationOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ActivationBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Medicines", x => x.Id);
                table.ForeignKey(
                    name: "FK_Medicines_DosageForms_DosageFormId",
                    column: x => x.DosageFormId,
                    principalTable: "DosageForms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Medicines_Manufacturers_ManufacturerId",
                    column: x => x.ManufacturerId,
                    principalTable: "Manufacturers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Medicines_MedicineBrands_MedicineBrandId",
                    column: x => x.MedicineBrandId,
                    principalTable: "MedicineBrands",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Medicines_MedicineCategories_MedicineCategoryId",
                    column: x => x.MedicineCategoryId,
                    principalTable: "MedicineCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Medicines_MedicineTypes_MedicineTypeId",
                    column: x => x.MedicineTypeId,
                    principalTable: "MedicineTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Medicines_MedicineUnits_BaseUnitId",
                    column: x => x.BaseUnitId,
                    principalTable: "MedicineUnits",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MedicineBatches",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ManufactureDate = table.Column<DateOnly>(type: "date", nullable: false),
                ExpiryDate = table.Column<DateOnly>(type: "date", nullable: false),
                CostPerBaseUnit = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                MedicineId = table.Column<int>(type: "int", nullable: false),
                SupplierId = table.Column<int>(type: "int", nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MedicineBatches", x => x.Id);
                table.ForeignKey(
                    name: "FK_MedicineBatches_Medicines_MedicineId",
                    column: x => x.MedicineId,
                    principalTable: "Medicines",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MedicineBatches_Suppliers_SupplierId",
                    column: x => x.SupplierId,
                    principalTable: "Suppliers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MedicineIngredients",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Strength = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                StrengthUnit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                MedicineId = table.Column<int>(type: "int", nullable: false),
                IngredientId = table.Column<int>(type: "int", nullable: false),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MedicineIngredients", x => x.Id);
                table.ForeignKey(
                    name: "FK_MedicineIngredients_Ingredients_IngredientId",
                    column: x => x.IngredientId,
                    principalTable: "Ingredients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MedicineIngredients_Medicines_MedicineId",
                    column: x => x.MedicineId,
                    principalTable: "Medicines",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "MedicinePackagings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                QuantityInBaseUnit = table.Column<int>(type: "int", nullable: false),
                SellingPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                IsDefaultSaleUnit = table.Column<bool>(type: "bit", nullable: false),
                IsDefaultPurchaseUnit = table.Column<bool>(type: "bit", nullable: false),
                MedicineId = table.Column<int>(type: "int", nullable: false),
                MedicineUnitId = table.Column<int>(type: "int", nullable: false),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ActivationOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ActivationBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MedicinePackagings", x => x.Id);
                table.ForeignKey(
                    name: "FK_MedicinePackagings_MedicineUnits_MedicineUnitId",
                    column: x => x.MedicineUnitId,
                    principalTable: "MedicineUnits",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MedicinePackagings_Medicines_MedicineId",
                    column: x => x.MedicineId,
                    principalTable: "Medicines",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MedicineBarcodes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                MedicinePackagingId = table.Column<int>(type: "int", nullable: false),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MedicineBarcodes", x => x.Id);
                table.ForeignKey(
                    name: "FK_MedicineBarcodes_MedicinePackagings_MedicinePackagingId",
                    column: x => x.MedicinePackagingId,
                    principalTable: "MedicinePackagings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<int>(type: "int", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<int>(type: "int", nullable: false),
                RoleId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Gender = table.Column<int>(type: "int", nullable: false),
                DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                HireDate = table.Column<DateOnly>(type: "date", nullable: true),
                TerminationDate = table.Column<DateOnly>(type: "date", nullable: true),
                ProfileImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                NationalId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                UserTypeId = table.Column<int>(type: "int", nullable: false),
                BranchId = table.Column<int>(type: "int", nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ActivationOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ActivationBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Address_City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Address_Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Address_Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                Address_Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                Address_Street = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUsers_UserTypes_UserTypeId",
                    column: x => x.UserTypeId,
                    principalTable: "UserTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<int>(type: "int", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Branches",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                LicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                ManagerUserId = table.Column<int>(type: "int", nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SoftDeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SoftDeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                Address_City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Address_Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Address_Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                Address_Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                Address_Street = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                ContactInfo_Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                ContactInfo_Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Branches", x => x.Id);
                table.ForeignKey(
                    name: "FK_Branches_AspNetUsers_ManagerUserId",
                    column: x => x.ManagerUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "BranchWorkingHours",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BranchId = table.Column<int>(type: "int", nullable: false),
                DayOfWeek = table.Column<int>(type: "int", nullable: false),
                IsClosed = table.Column<bool>(type: "bit", nullable: false),
                Open24Hours = table.Column<bool>(type: "bit", nullable: false),
                OpeningTime = table.Column<TimeOnly>(type: "time", nullable: true),
                ClosingTime = table.Column<TimeOnly>(type: "time", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BranchWorkingHours", x => x.Id);
                table.ForeignKey(
                    name: "FK_BranchWorkingHours_Branches_BranchId",
                    column: x => x.BranchId,
                    principalTable: "Branches",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Inventories",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                QuantityOnHand = table.Column<int>(type: "int", nullable: false),
                BranchId = table.Column<int>(type: "int", nullable: false),
                MedicineBatchId = table.Column<int>(type: "int", nullable: false),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Inventories", x => x.Id);
                table.ForeignKey(
                    name: "FK_Inventories_Branches_BranchId",
                    column: x => x.BranchId,
                    principalTable: "Branches",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Inventories_MedicineBatches_MedicineBatchId",
                    column: x => x.MedicineBatchId,
                    principalTable: "MedicineBatches",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Sales",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                SoldAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                BranchId = table.Column<int>(type: "int", nullable: false),
                SoldByUserId = table.Column<int>(type: "int", nullable: false),
                VoidedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                VoidedByUserId = table.Column<int>(type: "int", nullable: true),
                VoidReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sales", x => x.Id);
                table.ForeignKey(
                    name: "FK_Sales_AspNetUsers_SoldByUserId",
                    column: x => x.SoldByUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Sales_AspNetUsers_VoidedByUserId",
                    column: x => x.VoidedByUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Sales_Branches_BranchId",
                    column: x => x.BranchId,
                    principalTable: "Branches",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "StockMovements",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StockMovementTypeEnumType = table.Column<int>(type: "int", nullable: false),
                QuantityChange = table.Column<int>(type: "int", nullable: false),
                BalanceAfter = table.Column<int>(type: "int", nullable: false),
                UnitCost = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                ReferenceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                BranchId = table.Column<int>(type: "int", nullable: false),
                MedicineBatchId = table.Column<int>(type: "int", nullable: false),
                SupplierId = table.Column<int>(type: "int", nullable: true),
                CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StockMovements", x => x.Id);
                table.ForeignKey(
                    name: "FK_StockMovements_Branches_BranchId",
                    column: x => x.BranchId,
                    principalTable: "Branches",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockMovements_MedicineBatches_MedicineBatchId",
                    column: x => x.MedicineBatchId,
                    principalTable: "MedicineBatches",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockMovements_Suppliers_SupplierId",
                    column: x => x.SupplierId,
                    principalTable: "Suppliers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SaleItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Quantity = table.Column<int>(type: "int", nullable: false),
                QuantityInBaseUnit = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                UnitCost = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                LineTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                SaleId = table.Column<int>(type: "int", nullable: false),
                MedicinePackagingId = table.Column<int>(type: "int", nullable: false),
                MedicineBatchId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SaleItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_SaleItems_MedicineBatches_MedicineBatchId",
                    column: x => x.MedicineBatchId,
                    principalTable: "MedicineBatches",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SaleItems_MedicinePackagings_MedicinePackagingId",
                    column: x => x.MedicinePackagingId,
                    principalTable: "MedicinePackagings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SaleItems_Sales_SaleId",
                    column: x => x.SaleId,
                    principalTable: "Sales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUsers_BranchId",
            table: "AspNetUsers",
            column: "BranchId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUsers_NationalId",
            table: "AspNetUsers",
            column: "NationalId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUsers_UserTypeId",
            table: "AspNetUsers",
            column: "UserTypeId");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Branches_Code",
            table: "Branches",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Branches_LicenseNumber",
            table: "Branches",
            column: "LicenseNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Branches_ManagerUserId",
            table: "Branches",
            column: "ManagerUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Branches_Name",
            table: "Branches",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_BranchWorkingHours_BranchId_DayOfWeek",
            table: "BranchWorkingHours",
            columns: new[] { "BranchId", "DayOfWeek" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_DosageForms_Name",
            table: "DosageForms",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Ingredients_Name",
            table: "Ingredients",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Inventories_BranchId_MedicineBatchId",
            table: "Inventories",
            columns: new[] { "BranchId", "MedicineBatchId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Inventories_MedicineBatchId",
            table: "Inventories",
            column: "MedicineBatchId");

        migrationBuilder.CreateIndex(
            name: "IX_Manufacturers_Name",
            table: "Manufacturers",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicineBarcodes_Barcode",
            table: "MedicineBarcodes",
            column: "Barcode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicineBarcodes_MedicinePackagingId",
            table: "MedicineBarcodes",
            column: "MedicinePackagingId");

        migrationBuilder.CreateIndex(
            name: "IX_MedicineBatches_ExpiryDate",
            table: "MedicineBatches",
            column: "ExpiryDate");

        migrationBuilder.CreateIndex(
            name: "IX_MedicineBatches_MedicineId_BatchNumber",
            table: "MedicineBatches",
            columns: new[] { "MedicineId", "BatchNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicineBatches_SupplierId",
            table: "MedicineBatches",
            column: "SupplierId");

        migrationBuilder.CreateIndex(
            name: "IX_MedicineBrands_Name",
            table: "MedicineBrands",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicineCategories_Name",
            table: "MedicineCategories",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicineIngredients_IngredientId",
            table: "MedicineIngredients",
            column: "IngredientId");

        migrationBuilder.CreateIndex(
            name: "IX_MedicineIngredients_MedicineId_IngredientId",
            table: "MedicineIngredients",
            columns: new[] { "MedicineId", "IngredientId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicinePackagings_MedicineId_MedicineUnitId",
            table: "MedicinePackagings",
            columns: new[] { "MedicineId", "MedicineUnitId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicinePackagings_MedicineUnitId",
            table: "MedicinePackagings",
            column: "MedicineUnitId");

        migrationBuilder.CreateIndex(
            name: "IX_Medicines_BaseUnitId",
            table: "Medicines",
            column: "BaseUnitId");

        migrationBuilder.CreateIndex(
            name: "IX_Medicines_DosageFormId",
            table: "Medicines",
            column: "DosageFormId");

        migrationBuilder.CreateIndex(
            name: "IX_Medicines_ManufacturerId",
            table: "Medicines",
            column: "ManufacturerId");

        migrationBuilder.CreateIndex(
            name: "IX_Medicines_MedicineBrandId",
            table: "Medicines",
            column: "MedicineBrandId");

        migrationBuilder.CreateIndex(
            name: "IX_Medicines_MedicineCategoryId",
            table: "Medicines",
            column: "MedicineCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Medicines_MedicineTypeId",
            table: "Medicines",
            column: "MedicineTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Medicines_Name",
            table: "Medicines",
            column: "Name");

        migrationBuilder.CreateIndex(
            name: "IX_Medicines_ScientificName",
            table: "Medicines",
            column: "ScientificName");

        migrationBuilder.CreateIndex(
            name: "IX_Medicines_Sku",
            table: "Medicines",
            column: "Sku",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicineTypes_Name",
            table: "MedicineTypes",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MedicineUnits_Name",
            table: "MedicineUnits",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SaleItems_MedicineBatchId",
            table: "SaleItems",
            column: "MedicineBatchId");

        migrationBuilder.CreateIndex(
            name: "IX_SaleItems_MedicinePackagingId",
            table: "SaleItems",
            column: "MedicinePackagingId");

        migrationBuilder.CreateIndex(
            name: "IX_SaleItems_SaleId",
            table: "SaleItems",
            column: "SaleId");

        migrationBuilder.CreateIndex(
            name: "IX_Sales_BranchId_SoldAt",
            table: "Sales",
            columns: new[] { "BranchId", "SoldAt" });

        migrationBuilder.CreateIndex(
            name: "IX_Sales_Number",
            table: "Sales",
            column: "Number",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Sales_SoldByUserId",
            table: "Sales",
            column: "SoldByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Sales_VoidedByUserId",
            table: "Sales",
            column: "VoidedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_BranchId_MedicineBatchId",
            table: "StockMovements",
            columns: new[] { "BranchId", "MedicineBatchId" });

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_CreatedOn",
            table: "StockMovements",
            column: "CreatedOn");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_MedicineBatchId",
            table: "StockMovements",
            column: "MedicineBatchId");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_ReferenceNumber",
            table: "StockMovements",
            column: "ReferenceNumber");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_SupplierId",
            table: "StockMovements",
            column: "SupplierId");

        migrationBuilder.CreateIndex(
            name: "IX_Suppliers_Name",
            table: "Suppliers",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Suppliers_TaxNumber",
            table: "Suppliers",
            column: "TaxNumber",
            unique: true,
            filter: "[TaxNumber] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_UserTypes_Name",
            table: "UserTypes",
            column: "Name",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_AspNetUserClaims_AspNetUsers_UserId",
            table: "AspNetUserClaims",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_AspNetUserLogins_AspNetUsers_UserId",
            table: "AspNetUserLogins",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_AspNetUserRoles_AspNetUsers_UserId",
            table: "AspNetUserRoles",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_AspNetUsers_Branches_BranchId",
            table: "AspNetUsers",
            column: "BranchId",
            principalTable: "Branches",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Branches_AspNetUsers_ManagerUserId",
            table: "Branches");

        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "BranchWorkingHours");

        migrationBuilder.DropTable(
            name: "Inventories");

        migrationBuilder.DropTable(
            name: "MedicineBarcodes");

        migrationBuilder.DropTable(
            name: "MedicineIngredients");

        migrationBuilder.DropTable(
            name: "SaleItems");

        migrationBuilder.DropTable(
            name: "StockMovements");

        migrationBuilder.DropTable(
            name: "AspNetRoles");

        migrationBuilder.DropTable(
            name: "Ingredients");

        migrationBuilder.DropTable(
            name: "MedicinePackagings");

        migrationBuilder.DropTable(
            name: "Sales");

        migrationBuilder.DropTable(
            name: "MedicineBatches");

        migrationBuilder.DropTable(
            name: "Medicines");

        migrationBuilder.DropTable(
            name: "Suppliers");

        migrationBuilder.DropTable(
            name: "DosageForms");

        migrationBuilder.DropTable(
            name: "Manufacturers");

        migrationBuilder.DropTable(
            name: "MedicineBrands");

        migrationBuilder.DropTable(
            name: "MedicineCategories");

        migrationBuilder.DropTable(
            name: "MedicineTypes");

        migrationBuilder.DropTable(
            name: "MedicineUnits");

        migrationBuilder.DropTable(
            name: "AspNetUsers");

        migrationBuilder.DropTable(
            name: "Branches");

        migrationBuilder.DropTable(
            name: "UserTypes");
    }
}
