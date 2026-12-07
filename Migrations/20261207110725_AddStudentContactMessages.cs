using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillBridge.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentContactMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyProfileId = table.Column<int>(type: "int", nullable: false),
                    StudentProfileId = table.Column<int>(type: "int", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(2500)", maxLength: 2500, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StudentReply = table.Column<string>(type: "nvarchar(2500)", maxLength: 2500, nullable: true),
                    IsReadByStudent = table.Column<bool>(type: "bit", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RespondedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentContactMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentContactMessages_CompanyProfiles_CompanyProfileId",
                        column: x => x.CompanyProfileId,
                        principalTable: "CompanyProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentContactMessages_StudentProfiles_StudentProfileId",
                        column: x => x.StudentProfileId,
                        principalTable: "StudentProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentContactMessages_CompanyProfileId_SentAt",
                table: "StudentContactMessages",
                columns: new[] { "CompanyProfileId", "SentAt" });

            migrationBuilder.CreateIndex(
                name: "IX_StudentContactMessages_StudentProfileId_SentAt",
                table: "StudentContactMessages",
                columns: new[] { "StudentProfileId", "SentAt" });

            migrationBuilder.CreateIndex(
                name: "IX_StudentContactMessages_StudentProfileId_Status",
                table: "StudentContactMessages",
                columns: new[] { "StudentProfileId", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentContactMessages");
        }
    }
}
