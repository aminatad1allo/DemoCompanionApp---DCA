using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoCompanion.Api.Migrations
{
    /// <inheritdoc />
    public partial class Added_Enums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                table: "User");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Vehicle",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserRole",
                table: "User",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TripStatus",
                table: "Trip",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "UserRole",
                table: "User");

            migrationBuilder.DropColumn(
                name: "TripStatus",
                table: "Trip");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "User",
                type: "TEXT",
                nullable: true);
        }
    }
}
