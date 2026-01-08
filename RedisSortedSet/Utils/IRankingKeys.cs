using RedisSortedSet.Enum;

namespace RedisSortedSet.Utils;

public interface IRankingKeys
{
    public abstract static string GetGlobalKeyByPeriod(RankingPeriod period = RankingPeriod.AllTime, DateTime? date = null);
}
