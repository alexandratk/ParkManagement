using ParkManagement.Domain.Core;
using ParkManagement.Domain.Enums;

namespace ParkManagement.Domain.Models;

public class ParkingSlot : IBaseEntity
{
    public Guid Id { get; set; }

    public int SpaceNumber { get; set; }

    public Guid ParkId { get; set; }

    public ParkingPlaceType ParkingPlaceType { get; set; }

    public ICollection<ParkingSlotAssignment> ParkingSlotAssignments { get; set; } = [];
}
