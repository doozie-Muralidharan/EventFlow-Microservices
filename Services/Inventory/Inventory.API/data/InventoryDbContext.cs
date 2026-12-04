using Inventory.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(
        DbContextOptions<InventoryDbContext> options)
        : base(options)
    {
    }
    public DbSet<EventInventory> EventInventories =>
    Set<EventInventory>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<EventInventory>(entity =>
        {
            entity.HasIndex(e => e.EventId)
                .IsUnique();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_EventInventory_Capacity",
                    "\"TotalCapacity\" > 0");

                table.HasCheckConstraint(
    "CK_EventInventory_SeatCounts",
    "\"AvailableSeats\" >= 0 AND " +
    "\"ReservedSeats\" >= 0 AND " +
    "\"ConfirmedSeats\" >= 0");

                table.HasCheckConstraint(
                    "CK_EventInventory_TotalSeats",
                    "\"TotalCapacity\" = " +
                    "\"AvailableSeats\" + " +
                    "\"ReservedSeats\" + " +
                    "\"ConfirmedSeats\"");
            });
        });
        modelBuilder.Entity<Reservation>(entity =>
{
    entity.Property(r => r.Status)
        .HasConversion<string>();

    entity.HasOne<EventInventory>()
        .WithMany()
        .HasForeignKey(r => r.EventId)
        .HasPrincipalKey(i => i.EventId);
});
    }
}
