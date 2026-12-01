using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infolariet.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MainPages",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MainPageTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainPageText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainPageFilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainPageColor = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainPages", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "InfoPages",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InfoPageTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InfoPageText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InfoPageFilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainPageID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InfoPages", x => x.ID);
                    table.ForeignKey(
                        name: "FK_InfoPages_MainPages_MainPageID",
                        column: x => x.MainPageID,
                        principalTable: "MainPages",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Quizzes",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuizTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuizText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuizFilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainPageID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quizzes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Quizzes_MainPages_MainPageID",
                        column: x => x.MainPageID,
                        principalTable: "MainPages",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InfoSubPages",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InfoSubPageTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InfoSubPageText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InfoSubPageFilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InfoPageID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InfoSubPages", x => x.ID);
                    table.ForeignKey(
                        name: "FK_InfoSubPages_InfoPages_InfoPageID",
                        column: x => x.InfoPageID,
                        principalTable: "InfoPages",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HiScoreEntries",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AvatarFilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    QuizID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HiScoreEntries", x => x.ID);
                    table.ForeignKey(
                        name: "FK_HiScoreEntries_Quizzes_QuizID",
                        column: x => x.QuizID,
                        principalTable: "Quizzes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuestionFilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuestionTimeSeconds = table.Column<int>(type: "int", nullable: false),
                    QuestionOrder = table.Column<int>(type: "int", nullable: false),
                    QuestionPointValue = table.Column<int>(type: "int", nullable: false),
                    QuizID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Questions_Quizzes_QuizID",
                        column: x => x.QuizID,
                        principalTable: "Quizzes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AnswerOptions",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AnswerOptionText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Correct = table.Column<bool>(type: "bit", nullable: false),
                    QuestionID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnswerOptions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_AnswerOptions_Questions_QuestionID",
                        column: x => x.QuestionID,
                        principalTable: "Questions",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_AnswerOptions_QuestionID",
                table: "AnswerOptions",
                column: "QuestionID");

            migrationBuilder.CreateIndex(
                name: "IX_HiScoreEntries_QuizID",
                table: "HiScoreEntries",
                column: "QuizID");

            migrationBuilder.CreateIndex(
                name: "IX_InfoPages_MainPageID",
                table: "InfoPages",
                column: "MainPageID");

            migrationBuilder.CreateIndex(
                name: "IX_InfoSubPages_InfoPageID",
                table: "InfoSubPages",
                column: "InfoPageID");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_QuizID",
                table: "Questions",
                column: "QuizID");

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_MainPageID",
                table: "Quizzes",
                column: "MainPageID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "AnswerOptions");

            migrationBuilder.DropTable(
                name: "HiScoreEntries");

            migrationBuilder.DropTable(
                name: "InfoSubPages");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "InfoPages");

            migrationBuilder.DropTable(
                name: "Quizzes");

            migrationBuilder.DropTable(
                name: "MainPages");
        }
    }
}
