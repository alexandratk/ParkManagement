using ParkManagement.Domain.Core;

namespace ParkManagement.Domain.Models;

public class Park : IBaseEntity
{
    public Guid Id { get; set; }

    public ICollection<ParkingSlot> ParkingSlots { get; set; } = [];
}