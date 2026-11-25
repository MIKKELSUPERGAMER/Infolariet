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
                table: "MainPages",
                keyColumn: "ID",
                keyValue: new Guid("39008d8f-51f5-430b-8bae-1710416d7fea"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MainPages",
                columns: new[] { "ID", "MainPageColor", "MainPageFilePath", "MainPageText" },
                values: new object[] { new Guid("39008d8f-51f5-430b-8bae-1710416d7fea"), -16744448, "", "" });
        }
    }
}
