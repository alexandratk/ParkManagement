using ParkMagement.Application.DTOs.Common;

namespace ParkMagementApplication.DTOs.ReleaseParkingPlace;

public class ReleaseParkingPlaceResponseDto : ICommonResponseDto
{
    public required string VehicleReg { get; set; }
    public required double VehicleCharge { get; set; }
    public required DateTimeOffset TimeIn { get; set; }
    public required DateTimeOffset TimeOut { get; set; }
}
