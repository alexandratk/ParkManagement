using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkManagement.Domain.Models;

namespace ParkManagement.Infrastructure.DataContext.EntityConfigurations;

public class ParkEntityConfiguration : IEntityTypeConfiguration<Park>
{
    public void Configure(EntityTypeBuilder<Park> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasMany(x => x.ParkingSlots)
            .WithOne()
            .HasForeignKey(x => x.ParkId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
