using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkManagement.Domain.Models;

namespace ParkManagement.Infrastructure.DataContext.EntityConfigurations;

public class CarEntityConfiguration : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.VehicleRegistrationNumber);
    }
}
