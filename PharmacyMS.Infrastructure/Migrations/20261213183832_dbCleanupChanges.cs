using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmacyMS.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261213183832_dbCleanupChanges : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_AspNetUsers_NationalId",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "ActivationBy",
            table: "MedicineUnits");

        migrationBuilder.DropColumn(
            name: "ActivationOn",
            table: "MedicineUnits");

        migrationBuilder.DropColumn(
            name: "ActivationBy",
            table: "MedicineTypes");

        migrationBuilder.DropColumn(
            name: "ActivationOn",
            table: "MedicineTypes");

        migrationBuilder.DropColumn(
            name: "ActivationBy",
            table: "MedicinePackagings");

        migrationBuilder.DropColumn(
            name: "ActivationOn",
            table: "MedicinePackagings");

        migrationBuilder.DropColumn(
            name: "ActivationBy",
            table: "MedicineCategories");

        migrationBuilder.DropColumn(
            name: "ActivationOn",
            table: "MedicineCategories");

        migrationBuilder.DropColumn(
            name: "ActivationBy",
            table: "MedicineBrands");

        migrationBuilder.DropColumn(
            name: "ActivationOn",
            table: "MedicineBrands");

        migrationBuilder.DropColumn(
            name: "ActivationBy",
            table: "Manufacturers");

        migrationBuilder.DropColumn(
            name: "ActivationOn",
            table: "Manufacturers");

        migrationBuilder.DropColumn(
            name: "ActivationBy",
            table: "DosageForms");

        migrationBuilder.DropColumn(
            name: "ActivationOn",
            table: "DosageForms");

        migrationBuilder.AlterColumn<int>(
            name: "MedicineBrandId",
            table: "Medicines",
            type: "int",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.AlterColumn<DateOnly>(
            name: "HireDate",
            table: "AspNetUsers",
            type: "date",
            nullable: false,
            defaultValue: new DateOnly(1, 1, 1),
            oldClrType: typeof(DateOnly),
            oldType: "date",
            oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "BranchId",
            table: "AspNetUsers",
            type: "int",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUsers_NationalId",
            table: "AspNetUsers",
            column: "NationalId",
            unique: true,
            filter: "[SoftDeletedOn] IS NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_AspNetUsers_NationalId",
            table: "AspNetUsers");

        migrationBuilder.AddColumn<string>(
            name: "ActivationBy",
            table: "MedicineUnits",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ActivationOn",
            table: "MedicineUnits",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ActivationBy",
            table: "MedicineTypes",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ActivationOn",
            table: "MedicineTypes",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "MedicineBrandId",
            table: "Medicines",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddColumn<string>(
            name: "ActivationBy",
            table: "MedicinePackagings",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ActivationOn",
            table: "MedicinePackagings",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ActivationBy",
            table: "MedicineCategories",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ActivationOn",
            table: "MedicineCategories",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ActivationBy",
            table: "MedicineBrands",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ActivationOn",
            table: "MedicineBrands",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ActivationBy",
            table: "Manufacturers",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ActivationOn",
            table: "Manufacturers",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ActivationBy",
            table: "DosageForms",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ActivationOn",
            table: "DosageForms",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AlterColumn<DateOnly>(
            name: "HireDate",
            table: "AspNetUsers",
            type: "date",
            nullable: true,
            oldClrType: typeof(DateOnly),
            oldType: "date");

        migrationBuilder.AlterColumn<int>(
            name: "BranchId",
            table: "AspNetUsers",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUsers_NationalId",
            table: "AspNetUsers",
            column: "NationalId",
            unique: true);
    }
}
