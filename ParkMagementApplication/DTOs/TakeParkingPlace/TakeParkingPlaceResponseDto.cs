using ParkMagement.Application.DTOs.Common;

namespace ParkMagementApplication.DTOs.TakeParkingPlace;

public class TakeParkingPlaceResponseDto : ICommonResponseDto
{
    public required string VehicleReg { get; set; }
    public required int SpaceNumber { get; set; }
}
