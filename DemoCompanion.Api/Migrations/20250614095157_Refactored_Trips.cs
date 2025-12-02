using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoCompanion.Api.Migrations
{
    /// <inheritdoc />
    public partial class Refactored_Trips : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustomerName",
                table: "Trip");

            migrationBuilder.DropColumn(
                name: "DropoffCaptions",
                table: "Trip");

            migrationBuilder.DropColumn(
                name: "PickupCaptions",
                table: "Trip");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomerName",
                table: "Trip",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DropoffCaptions",
                table: "Trip",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PickupCaptions",
                table: "Trip",
                type: "TEXT",
                nullable: true);
        }
    }
}
