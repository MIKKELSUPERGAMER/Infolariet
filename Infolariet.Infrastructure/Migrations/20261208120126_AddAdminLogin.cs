using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infolariet.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminLogin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Kun Admin-ændringerne er beholdt. EF ville også slette og genindsætte al seed-data,
            // fordi SeedData laver nye tilfældige ID'er hver gang - det ville slette indhold under seed-stationen.
            migrationBuilder.RenameColumn(
                name: "Password",
                table: "Admins",
                newName: "PasswordHash");

            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "Admins",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "ID", "PasswordHash", "Username" },
                values: new object[] { new Guid("550dd150-4d16-43ab-97f4-d36bd4c4cfb0"), "AQAAAAIAAYagAAAAEFo15t5li3dtMxcwRkXJ/4vds2XJkHTz8hHVfVmm4h6Yodkd4xngBAqG+lssNNWt7Q==", "admin" });

            migrationBuilder.CreateIndex(
                name: "IX_Admins_Username",
                table: "Admins",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Admins_Username",
                table: "Admins");

            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "ID",
                keyValue: new Guid("550dd150-4d16-43ab-97f4-d36bd4c4cfb0"));

            migrationBuilder.DropColumn(
                name: "Username",
                table: "Admins");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "Admins",
                newName: "Password");
        }
    }
}
