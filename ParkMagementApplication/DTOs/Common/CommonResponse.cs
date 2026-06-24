namespace ParkMagement.Application.DTOs.Common;

public class CommonResponse<T> : ICommonResponse
    where T : ICommonResponseDto
{
    public T? Data { get; set; }
    public List<ErrorDto> Errors { get; set; } = [];
}
