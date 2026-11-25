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
                    MainPageColor = table.Column<int>(type: "int", nullable: false)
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
