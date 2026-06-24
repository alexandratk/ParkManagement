namespace ParkMagement.Application.DTOs.TakeParkingPlace;

internal class CarParkInfoDto
{
    public Guid CarId { get; set; }
    public required string VehicleRegistrationNumber { get; set; }
    public bool IsParked { get; set; }
}
