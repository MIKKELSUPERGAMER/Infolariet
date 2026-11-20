using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infolariet.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveHasDataSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "ID",
                keyValue: new Guid("c56e70f0-cad9-4e95-adf6-240824f7cf59"));

            migrationBuilder.DeleteData(
                table: "MainPages",
                keyColumn: "ID",
                keyValue: new Guid("3482d321-16ec-4904-8983-057f82714095"));

            migrationBuilder.AddColumn<byte[]>(
                name: "AvatarFile",
                table: "HiScoreEntries",
                type: "varbinary(max)",
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "HiScoreEntries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvatarFile",
                table: "HiScoreEntries");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "HiScoreEntries");

            migrationBuilder.InsertData(
                table: "Admins",
                column: "ID",
                value: new Guid("c56e70f0-cad9-4e95-adf6-240824f7cf59"));

            migrationBuilder.InsertData(
                table: "MainPages",
                column: "ID",
                value: new Guid("3482d321-16ec-4904-8983-057f82714095"));
        }
    }
}
