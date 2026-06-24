using ParkManagement.Domain.Core;

namespace ParkManagement.Domain.Models;

public class ParkingSlotAssignment : IBaseEntity
{
    public Guid Id { get; set; }

    public Guid CarId { get; set; }

    public Guid ParkingSlotId { get; set; }

    public DateTimeOffset TimeIn { get; set; }

    public DateTimeOffset? TimeOut { get; set; }

    public ParkingSlot? ParkingSlot { get; set; }

    public Car? Car { get; set; }
}
