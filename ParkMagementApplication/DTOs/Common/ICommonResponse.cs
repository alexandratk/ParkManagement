namespace ParkMagement.Application.DTOs.Common;

public interface ICommonResponse
{
    List<ErrorDto> Errors { get; set; }
}
