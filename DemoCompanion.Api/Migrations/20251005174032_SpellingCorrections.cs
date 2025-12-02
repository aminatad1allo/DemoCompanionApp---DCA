using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoCompanion.Api.Migrations
{
    /// <inheritdoc />
    public partial class SpellingCorrections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "IntergrationToken",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "AccesToken",
                table: "IntergrationToken",
                newName: "AccessToken");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "IntergrationToken",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "AccessToken",
                table: "IntergrationToken",
                newName: "AccesToken");
        }
    }
}
