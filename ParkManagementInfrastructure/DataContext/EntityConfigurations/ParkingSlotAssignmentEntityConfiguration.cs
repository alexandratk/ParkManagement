using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkManagement.Domain.Models;

namespace ParkManagement.Infrastructure.DataContext.EntityConfigurations;

public class ParkingSlotAssignmentEntityConfiguration : IEntityTypeConfiguration<ParkingSlotAssignment>
{
    public void Configure(EntityTypeBuilder<ParkingSlotAssignment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.ParkingSlot)
            .WithMany(x => x.ParkingSlotAssignments)
            .HasForeignKey(x => x.ParkingSlotId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Car)
            .WithMany(x => x.ParkingSlotAssignments)
            .HasForeignKey(x => x.CarId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
