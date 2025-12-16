namespace Blueberry.Prism.Api.Infrastructure.Utils;

public static class TimeUtils
{
    public static int ConvertTimeToMinutes(string timeString)
    {
        var parts = timeString.Split(':');
        if (
            parts.Length != 2
            || !int.TryParse(parts[0], out int hours)
            || !int.TryParse(parts[1], out int minutes)
        )
        {
            throw new ArgumentException(
                "Time string must be in format 'HH:mm'",
                nameof(timeString)
            );
        }

        return hours * 60 + minutes;
    }

    public static int ConvertTimeToMinutes(int hours, int minutes)
    {
        return hours * 60 + minutes;
    }
}
