namespace ParkMagement.Application.DTOs.Common;

public class ErrorDto
{
    public required string ErrorId { get; set; }

    public string? ErrorMessage { get; set; }
}
