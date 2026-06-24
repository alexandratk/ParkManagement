using ParkMagement.Application.DTOs.Common;

namespace ParkMagement.Application.DTOs.GetParkingInfo;

public class GetParkingInfoResponseDto : ICommonResponseDto
{
    public int AvailableSpaces { get; set; }
    public int OccupiedSpaces { get; set; }
}
