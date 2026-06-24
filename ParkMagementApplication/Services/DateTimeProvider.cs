namespace ParkMagementApplication.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow()
    {
        return DateTime.UtcNow;
    }
}
