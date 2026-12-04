using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EventInventories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EventId = table.Column<Guid>(type: "uuid", nullable: false),
                    TotalCapacity = table.Column<int>(type: "integer", nullable: false),
                    AvailableTickets = table.Column<int>(type: "integer", nullable: false),
                    ReservedTickets = table.Column<int>(type: "integer", nullable: false),
                    ConfirmedSeats = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventInventories", x => x.Id);
                    table.CheckConstraint("CK_EventInventory_Capacity", "\"TotalCapacity\" > 0");
                    table.CheckConstraint("CK_EventInventory_SeatCounts", "\"AvailableTickets\" >= 0 AND \"ReservedTickets\" >= 0 AND \"ConfirmedSeats\" >= 0");
                    table.CheckConstraint("CK_EventInventory_TotalSeats", "\"TotalCapacity\" = \"AvailableTickets\" + \"ReservedTickets\" + \"ConfirmedSeats\"");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventInventories_EventId",
                table: "EventInventories",
                column: "EventId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventInventories");
        }
    }
}
