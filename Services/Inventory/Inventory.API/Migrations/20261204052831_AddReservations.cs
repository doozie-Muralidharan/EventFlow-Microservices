using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.API.Migrations
{
    /// <inheritdoc />
    public partial class AddReservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_EventInventory_SeatCounts",
                table: "EventInventories");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EventInventory_TotalSeats",
                table: "EventInventories");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EventInventories_EventId",
                table: "EventInventories",
                column: "EventId");

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EventId = table.Column<Guid>(type: "uuid", nullable: false),
                    BookingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_EventInventories_EventId",
                        column: x => x.EventId,
                        principalTable: "EventInventories",
                        principalColumn: "EventId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_EventInventory_SeatCounts",
                table: "EventInventories",
                sql: "\"AvailableSeats\" >= 0 AND \"ReservedSeats\" >= 0 AND \"ConfirmedSeats\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EventInventory_TotalSeats",
                table: "EventInventories",
                sql: "\"TotalCapacity\" = \"AvailableSeats\" + \"ReservedSeats\" + \"ConfirmedSeats\"");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_EventId",
                table: "Reservations",
                column: "EventId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EventInventories_EventId",
                table: "EventInventories");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EventInventory_SeatCounts",
                table: "EventInventories");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EventInventory_TotalSeats",
                table: "EventInventories");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EventInventory_SeatCounts",
                table: "EventInventories",
                sql: "\"AvailableTickets\" >= 0 AND \"ReservedTickets\" >= 0 AND \"ConfirmedSeats\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EventInventory_TotalSeats",
                table: "EventInventories",
                sql: "\"TotalCapacity\" = \"AvailableTickets\" + \"ReservedTickets\" + \"ConfirmedSeats\"");
        }
    }
}
