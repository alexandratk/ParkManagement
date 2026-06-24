namespace ParkMagementApplication.Services;

public interface IDateTimeProvider
{
    DateTimeOffset UtcNow();
}
