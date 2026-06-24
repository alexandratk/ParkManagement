using ParkManagement.Domain.Core;

namespace ParkManagement.Domain.Models;

public class Car : IBaseEntity
{
    public Guid Id { get; set; }
    public required string VehicleRegistrationNumber { get; set; }

    public ICollection<ParkingSlotAssignment> ParkingSlotAssignments = [];
}
