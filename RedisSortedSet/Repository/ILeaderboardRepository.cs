using RedisSortedSet.Enum;
using RedisSortedSet.Models;

namespace RedisSortedSet.Repository;

public interface ILeaderboardRepository
{
    Task UpdateMemberPointsAsync(CreateLeaderboard createLeaderboard);
    Task<List<RankingEntry>> GetTopUserMonthlyRankAsync(DateTime createdAt, int limit = 10);
    Task<List<RankingEntry>> GetTopChurchMonthlyRankAsync(ChurchLeaderboardFilterParams filterParams);
    Task<long?> GetUserPositionAsync(string userId, RankingPeriod rankingPeriod = RankingPeriod.AllTime);
}
