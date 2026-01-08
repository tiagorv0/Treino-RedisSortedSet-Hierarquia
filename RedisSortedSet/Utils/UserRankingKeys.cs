using RedisSortedSet.Enum;

namespace RedisSortedSet.Utils;

public class UserRankingKeys : RankingKeys, IRankingKeys
{
    private const string UserAllTime = "ranking:users:alltime";
    private const string UserMonthly = "ranking:users:monthly:{0}";

    public static IReadOnlyCollection<string> AllKeys(DateTime? date = null) => new[]
    {
        UserAllTime,
        string.Format(UserMonthly, GetDateFormatted(date))
    };

    public static string GetGlobalKeyByPeriod(RankingPeriod period = RankingPeriod.AllTime, DateTime? date = null)
    {
        return period switch
        {
            RankingPeriod.AllTime => UserAllTime,
            RankingPeriod.Monthly => string.Format(UserMonthly, GetDateFormatted(date)),
            _ => UserAllTime
        };
    }
}
