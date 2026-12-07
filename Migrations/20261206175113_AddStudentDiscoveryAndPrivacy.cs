using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillBridge.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentDiscoveryAndPrivacy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AllowCompaniesToDownloadCv",
                table: "StudentProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Availability",
                table: "StudentProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsProfileVisibleToCompanies",
                table: "StudentProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Languages",
                table: "StudentProfiles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfilePhotoPath",
                table: "StudentProfiles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentProfiles_IsProfileVisibleToCompanies_City",
                table: "StudentProfiles",
                columns: new[] { "IsProfileVisibleToCompanies", "City" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentProfiles_IsProfileVisibleToCompanies_City",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "AllowCompaniesToDownloadCv",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "Availability",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "IsProfileVisibleToCompanies",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "Languages",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "ProfilePhotoPath",
                table: "StudentProfiles");
        }
    }
}
