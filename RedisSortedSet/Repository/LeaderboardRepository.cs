using RedisSortedSet.Enum;
using RedisSortedSet.Models;
using RedisSortedSet.Utils;
using StackExchange.Redis;

namespace RedisSortedSet.Repository;

public class LeaderboardRepository : ILeaderboardRepository
{
    private readonly IDatabase _db;

    public LeaderboardRepository(IConnectionMultiplexer connection)
    {
        _db = connection.GetDatabase();
    }

    public async Task UpdateMemberPointsAsync(CreateLeaderboard createLeaderboard)
    {
        var userKeys = UserRankingKeys.AllKeys();
        var churchKeys = ChurchRankingKeys.AllKeys(
            createLeaderboard.StateId, 
            createLeaderboard.AreaId, 
            createLeaderboard.RegionId);

        var listTask = new List<Task>();
        var batch = _db.CreateBatch();

        foreach (var key in userKeys)
        {
            var task = batch.SortedSetIncrementAsync(key, createLeaderboard.UserId, createLeaderboard.Points);
            listTask.Add(task);
        }

        foreach (var key in churchKeys)
        {
            var task = batch.SortedSetIncrementAsync(key, createLeaderboard.ChurchId, createLeaderboard.Points);
            listTask.Add(task);
        }

        batch.Execute();
        await Task.WhenAll(listTask);
    }

    public async Task<List<RankingEntry>> GetTopUserMonthlyRankAsync(DateTime createdAt, int limit = 10)
    {
        var entries = await _db.SortedSetRangeByRankWithScoresAsync(UserRankingKeys.GetGlobalKeyByPeriod(RankingPeriod.Monthly, createdAt), 0, limit - 1, Order.Descending);

        return entries.Select((e, index) => new RankingEntry
        {
            Id = e.Element.ToString(),
            Score = e.Score,
            Position = index + 1
        }).ToList();
    }

    public async Task<List<RankingEntry>> GetTopChurchMonthlyRankAsync(ChurchLeaderboardFilterParams filterParams)
    {
        var key = ChurchRankingKeys.GetKeyMontlyByFilterParams(filterParams);
        var entries = await _db.SortedSetRangeByRankWithScoresAsync(
            key, 
            0, 
            filterParams.Limit - 1, 
            Order.Descending);

        return entries.Select((e, index) => new RankingEntry
        {
            Id = e.Element.ToString(),
            Score = e.Score,
            Position = index + 1
        }).ToList();
    }

    public async Task<long?> GetUserPositionAsync(string userId, RankingPeriod rankingPeriod = RankingPeriod.AllTime)
    {
        var rank = await _db.SortedSetRankAsync(UserRankingKeys.GetGlobalKeyByPeriod(rankingPeriod), userId, Order.Descending);
        return rank.HasValue ? rank + 1 : null;
    }
}
