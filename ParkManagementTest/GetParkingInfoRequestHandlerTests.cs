using MockQueryable.Moq;
using Moq;
using ParkMagement.Application.Core;
using ParkMagement.Application.Queries.GetParkingInfo;
using ParkManagement.Domain.Models;

namespace ParkManagement.Tests;

[TestFixture]
public class GetParkingInfoRequestHandlerTests
{
    private readonly Mock<IParkManagementRepository<ParkingSlot>> _repositoryMock = new();

    [Test]
    public async Task Should_Return_BothCountsAsZero_WhenParkHasNoSlots()
    {
        Guid parkId = Guid.NewGuid();
        SetupParkingSlots([]);
        GetParkingInfoQuery request = new() { ParkId = parkId };
        GetParkingInfoQueryHandler handler = GetHandler();

        GetParkingInfoResponse result = await handler.Handle(request, CancellationToken.None);

        Assert.That(result.Data, Is.Not.Null);
        Assert.That(result.Data!.AvailableSpaces, Is.EqualTo(0));
        Assert.That(result.Data.OccupiedSpaces, Is.EqualTo(0));
    }

    [Test]
    public async Task Should_Return_OccupiedSpacesAsZero_WhenAllSlotsAreFree()
    {
        Guid parkId = Guid.NewGuid();
        List<ParkingSlot> parkingSlots =
        [
            new ParkingSlot { ParkId = parkId, ParkingSlotAssignments = [] },
            new ParkingSlot { ParkId = parkId, ParkingSlotAssignments = [] },
            new ParkingSlot { ParkId = parkId, ParkingSlotAssignments = [] }
        ];
        SetupParkingSlots(parkingSlots);
        GetParkingInfoQuery request = new() { ParkId = parkId };
        GetParkingInfoQueryHandler handler = GetHandler();

        GetParkingInfoResponse result = await handler.Handle(request, CancellationToken.None);

        Assert.That(result.Data, Is.Not.Null);
        Assert.That(result.Data!.AvailableSpaces, Is.EqualTo(3));
        Assert.That(result.Data.OccupiedSpaces, Is.EqualTo(0));
    }

    [Test]
    public async Task Should_Return_BothCountsAsZero_WhenSlotsBelongToDifferentPark()
    {
        Guid parkId = Guid.NewGuid();
        Guid otherParkId = Guid.NewGuid();
        List<ParkingSlot> parkingSlots =
        [
            new ParkingSlot
            {
                ParkId = otherParkId,
                ParkingSlotAssignments =
                [
                    new ParkingSlotAssignment { TimeIn = DateTimeOffset.UtcNow, TimeOut = null }
                ]
            }
        ];
        SetupParkingSlots(parkingSlots);
        GetParkingInfoQuery request = new() { ParkId = parkId };
        GetParkingInfoQueryHandler handler = GetHandler();

        GetParkingInfoResponse result = await handler.Handle(request, CancellationToken.None);

        Assert.That(result.Data, Is.Not.Null);
        Assert.That(result.Data!.AvailableSpaces, Is.EqualTo(0));
        Assert.That(result.Data.OccupiedSpaces, Is.EqualTo(0));
    }

    [Test]
    public async Task Should_Return_CorrectCounts_WhenSomeSlotsAreOccupied()
    {
        Guid parkId = Guid.NewGuid();
        List<ParkingSlot> parkingSlots =
        [
            new ParkingSlot
            {
                ParkId = parkId,
                ParkingSlotAssignments =
                [
                    new ParkingSlotAssignment { TimeIn = DateTimeOffset.UtcNow, TimeOut = null }
                ]
            },
            new ParkingSlot
            {
                ParkId = parkId,
                ParkingSlotAssignments =
                [
                    new ParkingSlotAssignment { TimeIn = DateTimeOffset.UtcNow.AddHours(-1), TimeOut = DateTimeOffset.UtcNow }
                ]
            },
            new ParkingSlot { ParkId = parkId, ParkingSlotAssignments = [] }
        ];
        SetupParkingSlots(parkingSlots);
        GetParkingInfoQuery request = new() { ParkId = parkId };
        GetParkingInfoQueryHandler handler = GetHandler();

        GetParkingInfoResponse result = await handler.Handle(request, CancellationToken.None);

        Assert.That(result.Data, Is.Not.Null);
        Assert.That(result.Data!.AvailableSpaces, Is.EqualTo(2));
        Assert.That(result.Data.OccupiedSpaces, Is.EqualTo(1));
    }

    [Test]
    public async Task Should_Return_OccupiedSpacesEqualsTotalSpaces_WhenAllSlotsAreOccupied()
    {
        Guid parkId = Guid.NewGuid();
        List<ParkingSlot> parkingSlots =
        [
            new ParkingSlot
            {
                ParkId = parkId,
                ParkingSlotAssignments =
                [
                    new ParkingSlotAssignment { TimeIn = DateTimeOffset.UtcNow, TimeOut = null }
                ]
            },
            new ParkingSlot
            {
                ParkId = parkId,
                ParkingSlotAssignments =
                [
                    new ParkingSlotAssignment { TimeIn = DateTimeOffset.UtcNow, TimeOut = null }
                ]
            }
        ];
        SetupParkingSlots(parkingSlots);
        GetParkingInfoQuery request = new() { ParkId = parkId };
        GetParkingInfoQueryHandler handler = GetHandler();

        GetParkingInfoResponse result = await handler.Handle(request, CancellationToken.None);

        Assert.That(result.Data, Is.Not.Null);
        Assert.That(result.Data!.AvailableSpaces, Is.EqualTo(0));
        Assert.That(result.Data.OccupiedSpaces, Is.EqualTo(2));
    }

    private void SetupParkingSlots(List<ParkingSlot> parkingSlots)
    {
        _repositoryMock
            .Setup(r => r.AsQueryable())
            .Returns(parkingSlots.AsQueryable().BuildMock());
    }

    private GetParkingInfoQueryHandler GetHandler() =>
        new(_repositoryMock.Object);
}
