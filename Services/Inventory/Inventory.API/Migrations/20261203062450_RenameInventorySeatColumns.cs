using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.API.Migrations
{
    /// <inheritdoc />
    public partial class RenameInventorySeatColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReservedTickets",
                table: "EventInventories",
                newName: "ReservedSeats");

            migrationBuilder.RenameColumn(
                name: "AvailableTickets",
                table: "EventInventories",
                newName: "AvailableSeats");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReservedSeats",
                table: "EventInventories",
                newName: "ReservedTickets");

            migrationBuilder.RenameColumn(
                name: "AvailableSeats",
                table: "EventInventories",
                newName: "AvailableTickets");
        }
    }
}
