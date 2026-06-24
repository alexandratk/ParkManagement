using Microsoft.EntityFrameworkCore;
using ParkManagement.Domain.Enums;
using ParkManagement.Domain.Models;

namespace ParkManagement.Infrastructure.DataContext.Helper;

public static class DatabaseSeeder
{
    private static readonly Guid DefaultParkId = Guid.Parse("7828e551-bd7c-4b73-88cc-9c5ed2529b8e");

    private static readonly ParkingPlaceType[] ParkingPlaceTypes =
    [
        ParkingPlaceType.Small,
        ParkingPlaceType.Medium,
        ParkingPlaceType.Large
    ];

    public static async Task SeedAsync(DbContext dbContext, CancellationToken cancellationToken = default)
    {
        var park = await dbContext.Set<Park>()
            .FirstOrDefaultAsync(x => x.Id == DefaultParkId, cancellationToken);

        if (park is null)
        {
            park = new Park { Id = DefaultParkId };
            dbContext.Set<Park>().Add(park);
        }

        var hasSlots = await dbContext.Set<ParkingSlot>()
            .AnyAsync(x => x.ParkId == DefaultParkId, cancellationToken);

        if (!hasSlots)
            dbContext.Set<ParkingSlot>().AddRange(CreateDefaultParkingSlots(count: 10));

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public static void Seed(DbContext dbContext) =>
        SeedAsync(dbContext).GetAwaiter().GetResult();

    private static IEnumerable<ParkingSlot> CreateDefaultParkingSlots(int count) =>
        Enumerable.Range(1, count)
            .Select(spaceNumber => new ParkingSlot
            {
                Id = Guid.NewGuid(),
                ParkId = DefaultParkId,
                ParkingPlaceType = ParkingPlaceTypes[(spaceNumber - 1) % ParkingPlaceTypes.Length],
                SpaceNumber = spaceNumber
            });
}
