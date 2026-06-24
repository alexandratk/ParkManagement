using Microsoft.EntityFrameworkCore;
using ParkManagement.Domain.Models;
using ParkManagement.Infrastructure.DataContext.Helper;

namespace ParkManagement.Infrastructure.DataContext;

public class ParkManagementDataContext : DbContext
{
    public ParkManagementDataContext(DbContextOptions<ParkManagementDataContext> options) : base(options)
    {

    }

    public DbSet<Car> Cars { get; set; }

    public DbSet<Park> Parks { get; set; }

    public DbSet<ParkingSlot> ParkingSlots { get; set; }

    public DbSet<ParkingSlotAssignment> ParkingSlotAssignments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ParkManagementDataContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.UseSeeding((dbContext, _) => DatabaseSeeder.Seed(dbContext));
        optionsBuilder.UseAsyncSeeding((dbContext, _, ct) => DatabaseSeeder.SeedAsync(dbContext, ct));
    }
}
