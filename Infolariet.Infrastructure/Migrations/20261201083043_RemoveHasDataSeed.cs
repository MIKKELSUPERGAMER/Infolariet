using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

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
                keyValue: new Guid("52519c99-68b2-4261-90a2-85f9077e09c7"));

            migrationBuilder.DeleteData(
                table: "AnswerOptions",
                keyColumn: "ID",
                keyValue: new Guid("9e19d37d-8de6-4141-af43-c73b03ecb7fd"));

            migrationBuilder.DeleteData(
                table: "HiScoreEntries",
                keyColumn: "ID",
                keyValue: new Guid("f1ea57e8-e660-462d-8294-eeb2011e14f0"));

            migrationBuilder.DeleteData(
                table: "InfoSubPages",
                keyColumn: "ID",
                keyValue: new Guid("e32c95be-3996-443e-b5ba-f3f91e92a515"));

            migrationBuilder.DeleteData(
                table: "InfoPages",
                keyColumn: "ID",
                keyValue: new Guid("aa9517b9-df0d-43d7-b9bc-494bdc1c29a3"));

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "ID",
                keyValue: new Guid("951fdd74-cf27-4e3a-afe5-8de2905b6ed8"));

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "ID",
                keyValue: new Guid("d2ee12b1-589f-49cc-b678-b05a4f5e4ea9"));

            migrationBuilder.DeleteData(
                table: "Quizzes",
                keyColumn: "ID",
                keyValue: new Guid("35ac8688-f86f-49a3-835b-2753f230a049"));

            migrationBuilder.DeleteData(
                table: "MainPages",
                keyColumn: "ID",
                keyValue: new Guid("89ebd070-e54b-416d-8705-a49251b19a94"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MainPages",
                columns: new[] { "ID", "MainPageColor", "MainPageFilePath", "MainPageText", "MainPageTitle" },
                values: new object[] { new Guid("89ebd070-e54b-416d-8705-a49251b19a94"), "forestgreen", "images/jotchua.jpg", "Placeholder MainPage Text", "Placeholder MainPage Title" });

            migrationBuilder.InsertData(
                table: "InfoPages",
                columns: new[] { "ID", "InfoPageFilePath", "InfoPageText", "InfoPageTitle", "MainPageID" },
                values: new object[] { new Guid("aa9517b9-df0d-43d7-b9bc-494bdc1c29a3"), "images/jotchua.jpg", "Placeholder InfoPage Text", "Placeholder InfoPage Title", new Guid("89ebd070-e54b-416d-8705-a49251b19a94") });

            migrationBuilder.InsertData(
                table: "Quizzes",
                columns: new[] { "ID", "MainPageID", "QuizFilePath", "QuizText", "QuizTitle" },
                values: new object[] { new Guid("35ac8688-f86f-49a3-835b-2753f230a049"), new Guid("89ebd070-e54b-416d-8705-a49251b19a94"), "images/jotchua.jpg", "Placeholder Quiz Text", "Placeholder Quiz Title" });

            migrationBuilder.InsertData(
                table: "HiScoreEntries",
                columns: new[] { "ID", "AvatarFilePath", "Name", "QuizID", "Score" },
                values: new object[] { new Guid("f1ea57e8-e660-462d-8294-eeb2011e14f0"), "images/jotchua.jpg", "Placeholder Name", new Guid("35ac8688-f86f-49a3-835b-2753f230a049"), 0 });

            migrationBuilder.InsertData(
                table: "InfoSubPages",
                columns: new[] { "ID", "InfoPageID", "InfoSubPageFilePath", "InfoSubPageText", "InfoSubPageTitle" },
                values: new object[] { new Guid("e32c95be-3996-443e-b5ba-f3f91e92a515"), new Guid("aa9517b9-df0d-43d7-b9bc-494bdc1c29a3"), "images/jotchua.jpg", "Placeholder InfoSubPage Text", "Placeholder InfoSubPage Title" });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "ID", "QuestionFilePath", "QuestionOrder", "QuestionPointValue", "QuestionText", "QuestionTimeSeconds", "QuizID" },
                values: new object[,]
                {
                    { new Guid("951fdd74-cf27-4e3a-afe5-8de2905b6ed8"), "images/jotchua.jpg", 1, 10, "Placeholder Question", 30, new Guid("35ac8688-f86f-49a3-835b-2753f230a049") },
                    { new Guid("d2ee12b1-589f-49cc-b678-b05a4f5e4ea9"), "images/jotchua.jpg", 2, 10, "Placeholder Question", 30, new Guid("35ac8688-f86f-49a3-835b-2753f230a049") }
                });

            migrationBuilder.InsertData(
                table: "AnswerOptions",
                columns: new[] { "ID", "AnswerOptionText", "Correct", "QuestionID" },
                values: new object[,]
                {
                    { new Guid("52519c99-68b2-4261-90a2-85f9077e09c7"), "Placeholder Answer Option", false, new Guid("951fdd74-cf27-4e3a-afe5-8de2905b6ed8") },
                    { new Guid("9e19d37d-8de6-4141-af43-c73b03ecb7fd"), "Placeholder Answer Option", false, new Guid("d2ee12b1-589f-49cc-b678-b05a4f5e4ea9") }
                });
        }
    }
}
