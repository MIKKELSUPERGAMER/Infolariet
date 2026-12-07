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
                values: new object[] { new Guid("9e07678c-beed-4c63-92cf-cbb4d7e1ba8c"), "forestgreen", "images/jotchua.jpg", "Velkommen til Genbrugsbyen!", "Genbrugsbyen" });

            migrationBuilder.InsertData(
                table: "InfoPages",
                columns: new[] { "ID", "InfoPageFilePath", "InfoPageText", "InfoPageTitle", "MainPageID" },
                values: new object[] { new Guid("f0a15a55-4068-4ffc-850b-1b5ffb52e7b1"), "images/jotchua.jpg", "På denne side kan du læse om affaldssortering.", "Affaldssortering", new Guid("9e07678c-beed-4c63-92cf-cbb4d7e1ba8c") });

            migrationBuilder.InsertData(
                table: "Quizzes",
                columns: new[] { "ID", "MainPageID", "QuizFilePath", "QuizText", "QuizTitle" },
                values: new object[] { new Guid("f1317067-f606-40f1-90aa-2248803fe186"), new Guid("9e07678c-beed-4c63-92cf-cbb4d7e1ba8c"), "images/jotchua.jpg", "Denne quiz tester din viden om affaldssortering.", "Sorteringsquiz" });

            migrationBuilder.InsertData(
                table: "HiScoreEntries",
                columns: new[] { "ID", "AvatarFilePath", "Name", "QuizID", "Score" },
                values: new object[] { new Guid("d00c5397-2cf1-48fe-8492-f32ca0583009"), "images/jotchua.jpg", "Mikkel Hedegaard", new Guid("f1317067-f606-40f1-90aa-2248803fe186"), 100 });

            migrationBuilder.InsertData(
                table: "InfoSubPages",
                columns: new[] { "ID", "InfoPageID", "InfoSubPageFilePath", "InfoSubPageText", "InfoSubPageTitle" },
                values: new object[,]
                {
                    { new Guid("41f31be8-dc3b-41b5-a377-861829d76f8d"), new Guid("f0a15a55-4068-4ffc-850b-1b5ffb52e7b1"), "images/jotchua.jpg", "Dette er en kort beskrivelse af Undermenu 2.", "Undermenu 2" },
                    { new Guid("ad6668ca-2d6a-4d0d-bab1-d16c3fe6a94a"), new Guid("f0a15a55-4068-4ffc-850b-1b5ffb52e7b1"), "images/jotchua.jpg", "Dette er en kort beskrivelse af Undermenu 1.", "Undermenu 1" }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "ID", "QuestionFilePath", "QuestionOrder", "QuestionPointValue", "QuestionText", "QuestionTimeSeconds", "QuizID" },
                values: new object[,]
                {
                    { new Guid("1547dbbd-bf0d-427f-802e-b927889a1b3b"), "images/jotchua.jpg", 1, 100, "Sandt eller falskt, papirservietter SKAL i restaffald (sort pose).", 30, new Guid("f1317067-f606-40f1-90aa-2248803fe186") },
                    { new Guid("5632d789-9596-4c01-8ee9-901f14d9f4b5"), "images/jotchua.jpg", 2, 100, "I hvilken by ligger Økolariet?", 30, new Guid("f1317067-f606-40f1-90aa-2248803fe186") }
                });

            migrationBuilder.InsertData(
                table: "AnswerOptions",
                columns: new[] { "ID", "AnswerOptionText", "Correct", "QuestionID" },
                values: new object[,]
                {
                    { new Guid("24dc126a-10b2-4ccf-a269-505a97db1a41"), "Kolding", false, new Guid("5632d789-9596-4c01-8ee9-901f14d9f4b5") },
                    { new Guid("2f38e3ed-3ce1-4103-9661-5f2774f4a019"), "Falskt", true, new Guid("1547dbbd-bf0d-427f-802e-b927889a1b3b") },
                    { new Guid("5c54ac53-55aa-40dc-a9c7-dff6ffbfa883"), "Sandt", false, new Guid("1547dbbd-bf0d-427f-802e-b927889a1b3b") },
                    { new Guid("7a0ec5ff-82c8-43fc-819b-ff2a0e789af2"), "Horsens", false, new Guid("5632d789-9596-4c01-8ee9-901f14d9f4b5") },
                    { new Guid("b006b8f7-17fe-4e4d-b691-fb6204e29b20"), "Vejle", true, new Guid("5632d789-9596-4c01-8ee9-901f14d9f4b5") },
                    { new Guid("cefc381b-a9ae-4760-8a84-89ddc08d19e2"), "Bredsten", false, new Guid("5632d789-9596-4c01-8ee9-901f14d9f4b5") }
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
