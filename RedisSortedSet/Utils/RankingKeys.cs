namespace RedisSortedSet.Utils;

public abstract class RankingKeys
{
    protected static string GetDateFormatted(DateTime? dateTime = null)
    {
        if (dateTime.HasValue && dateTime.Value.Date > DateTime.UtcNow.Date)
            throw new ArgumentException("The provided date cannot be in the future.", nameof(dateTime));

        return dateTime is null ? DateTime.UtcNow.ToString("yyyy-MM") : dateTime.Value.ToString("yyyy-MM");
    }
}
