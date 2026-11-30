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
                table: "AnswerOptions",
                keyColumn: "ID",
                keyValue: new Guid("0017bced-45d7-4104-98da-cb065722401d"));

            migrationBuilder.DeleteData(
                table: "HiScoreEntries",
                keyColumn: "ID",
                keyValue: new Guid("42516d07-0a3f-4223-a827-2c4566e21b49"));

            migrationBuilder.DeleteData(
                table: "InfoSubPages",
                keyColumn: "ID",
                keyValue: new Guid("a5c4db78-3f2a-4204-a495-641ae973484f"));

            migrationBuilder.DeleteData(
                table: "InfoPages",
                keyColumn: "ID",
                keyValue: new Guid("582ced67-7ff6-454b-871c-de79ddfdabc9"));

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "ID",
                keyValue: new Guid("3a457fb8-29f2-46f7-88ad-797e6f59d51b"));

            migrationBuilder.DeleteData(
                table: "Quizzes",
                keyColumn: "ID",
                keyValue: new Guid("28b4fb8a-d1ef-4d70-88f9-0d1f31e61f35"));

            migrationBuilder.DeleteData(
                table: "MainPages",
                keyColumn: "ID",
                keyValue: new Guid("731c86bd-679b-4b38-ab3a-b02baa2824b5"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MainPages",
                columns: new[] { "ID", "MainPageColor", "MainPageFilePath", "MainPageText", "MainPageTitle" },
                values: new object[] { new Guid("731c86bd-679b-4b38-ab3a-b02baa2824b5"), -16744448, "", "", "" });

            migrationBuilder.InsertData(
                table: "InfoPages",
                columns: new[] { "ID", "InfoPageFilePath", "InfoPageText", "MainPageID" },
                values: new object[] { new Guid("582ced67-7ff6-454b-871c-de79ddfdabc9"), "", "", new Guid("731c86bd-679b-4b38-ab3a-b02baa2824b5") });

            migrationBuilder.InsertData(
                table: "Quizzes",
                columns: new[] { "ID", "MainPageID", "QuizFilePath", "QuizText" },
                values: new object[] { new Guid("28b4fb8a-d1ef-4d70-88f9-0d1f31e61f35"), new Guid("731c86bd-679b-4b38-ab3a-b02baa2824b5"), "", "" });

            migrationBuilder.InsertData(
                table: "HiScoreEntries",
                columns: new[] { "ID", "AvatarFilePath", "Name", "QuizID", "Score" },
                values: new object[] { new Guid("42516d07-0a3f-4223-a827-2c4566e21b49"), "", "", new Guid("28b4fb8a-d1ef-4d70-88f9-0d1f31e61f35"), 0 });

            migrationBuilder.InsertData(
                table: "InfoSubPages",
                columns: new[] { "ID", "InfoPageID", "InfoSubPageFilePath", "InfoSubPageText" },
                values: new object[] { new Guid("a5c4db78-3f2a-4204-a495-641ae973484f"), new Guid("582ced67-7ff6-454b-871c-de79ddfdabc9"), "", "" });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "ID", "QuestionFilePath", "QuestionOrder", "QuestionPointValue", "QuestionText", "QuestionTimeSeconds", "QuizID" },
                values: new object[] { new Guid("3a457fb8-29f2-46f7-88ad-797e6f59d51b"), "", 0, 10, "", 30, new Guid("28b4fb8a-d1ef-4d70-88f9-0d1f31e61f35") });

            migrationBuilder.InsertData(
                table: "AnswerOptions",
                columns: new[] { "ID", "AnswerOptionText", "Correct", "QuestionID" },
                values: new object[] { new Guid("0017bced-45d7-4104-98da-cb065722401d"), "", false, new Guid("3a457fb8-29f2-46f7-88ad-797e6f59d51b") });
        }
    }
}
