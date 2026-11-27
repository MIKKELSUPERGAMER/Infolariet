using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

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
                values: new object[] { new Guid("6e066270-d101-4c86-b3ba-72575b62a0c1"), "forestgreen", "images/jotchua.jpg", "Placeholder MainPage Text", "Placeholder MainPage Title" });

            migrationBuilder.InsertData(
                table: "InfoPages",
                columns: new[] { "ID", "InfoPageFilePath", "InfoPageText", "InfoPageTitle", "MainPageID" },
                values: new object[] { new Guid("4d36f76d-7dbe-4898-b875-a7525b652f5d"), "images/jotchua.jpg", "Placeholder InfoPage Text", "Placeholder InfoPage Title", new Guid("6e066270-d101-4c86-b3ba-72575b62a0c1") });

            migrationBuilder.InsertData(
                table: "Quizzes",
                columns: new[] { "ID", "MainPageID", "QuizFilePath", "QuizText", "QuizTitle" },
                values: new object[] { new Guid("915dad56-ad8d-45a7-949d-3b323b93b5ba"), new Guid("6e066270-d101-4c86-b3ba-72575b62a0c1"), "images/jotchua.jpg", "Placeholder Quiz Text", "Placeholder Quiz Title" });

            migrationBuilder.InsertData(
                table: "HiScoreEntries",
                columns: new[] { "ID", "AvatarFilePath", "Name", "QuizID", "Score" },
                values: new object[] { new Guid("cd7d4d8c-6401-4a48-9b87-b5dc1d18e66d"), "images/jotchua.jpg", "Placeholder Name", new Guid("915dad56-ad8d-45a7-949d-3b323b93b5ba"), 0 });

            migrationBuilder.InsertData(
                table: "InfoSubPages",
                columns: new[] { "ID", "InfoPageID", "InfoSubPageFilePath", "InfoSubPageText", "InfoSubPageTitle" },
                values: new object[] { new Guid("7c68e76c-800e-4410-9500-581b8998cdeb"), new Guid("4d36f76d-7dbe-4898-b875-a7525b652f5d"), "images/jotchua.jpg", "Placeholder InfoSubPage Text", "Placeholder InfoSubPage Title" });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "ID", "QuestionFilePath", "QuestionOrder", "QuestionPointValue", "QuestionText", "QuestionTimeSeconds", "QuizID" },
                values: new object[] { new Guid("eea265c5-8aea-4a7a-91a3-f03eb977d4df"), "images/jotchua.jpg", 0, 10, "Placeholder Question", 30, new Guid("915dad56-ad8d-45a7-949d-3b323b93b5ba") });

            migrationBuilder.InsertData(
                table: "AnswerOptions",
                columns: new[] { "ID", "AnswerOptionText", "Correct", "QuestionID" },
                values: new object[] { new Guid("d716aadc-75a6-4c8c-a292-19734dc09311"), "Placeholder Answer Option", false, new Guid("eea265c5-8aea-4a7a-91a3-f03eb977d4df") });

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
