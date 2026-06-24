using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkManagement.Domain.Models;

namespace ParkManagement.Infrastructure.DataContext.EntityConfigurations;

public class ParkingSlotEntityConfiguration : IEntityTypeConfiguration<ParkingSlot>
{
    public void Configure(EntityTypeBuilder<ParkingSlot> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.SpaceNumber, x.ParkId }).IsUnique();
    }
}
