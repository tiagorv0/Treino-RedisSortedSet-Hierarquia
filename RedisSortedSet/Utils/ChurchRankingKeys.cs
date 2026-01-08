using RedisSortedSet.Enum;
using RedisSortedSet.Models;

namespace RedisSortedSet.Utils;

public class ChurchRankingKeys : RankingKeys, IRankingKeys
{
    private const string ChurchGlobalAllTime = "ranking:churches:global:alltime";
    private const string ChurchGlobalMonthly = "ranking:churches:global:monthly:{0}"; 

    private const string ChurchStateAllTime = "ranking:churches:state:{0}:alltime"; 
    private const string ChurchStateMonthly = "ranking:churches:state:{0}:monthly:{1}"; 

    private const string ChurchAreaAllTime = "ranking:churches:state:{0}:area:{1}:alltime"; 
    private const string ChurchAreaMonthly = "ranking:churches:state:{0}:area:{1}:monthly:{2}"; 

    private const string ChurchBlocoAllTime = "ranking:churches:state:{0}:area:{1}:bloco:{2}:alltime";
    private const string ChurchBlocoMonthly = "ranking:churches:state:{0}:area:{1}:bloco:{2}:monthly:{3}";

    public static IReadOnlyCollection<string> AllKeys(string stateId, string areaId, string regionId, DateTime? date = null)
    {
        return new[]
        {
            ChurchGlobalAllTime,
            string.Format(ChurchGlobalMonthly, GetDateFormatted(date)),
            string.Format(ChurchStateAllTime, stateId),
            string.Format(ChurchStateMonthly, stateId, GetDateFormatted(date)),
            string.Format(ChurchAreaAllTime, stateId, areaId),
            string.Format(ChurchAreaMonthly, stateId, areaId, GetDateFormatted(date)),
            string.Format(ChurchBlocoAllTime, stateId, areaId, regionId),
            string.Format(ChurchBlocoMonthly, stateId, areaId, regionId, GetDateFormatted(date))
        };
    }

    public static string GetGlobalKeyByPeriod(RankingPeriod period = RankingPeriod.AllTime, DateTime? date = null)
    {
        return period switch
        {
            RankingPeriod.AllTime => ChurchGlobalAllTime,
            RankingPeriod.Monthly => string.Format(ChurchGlobalMonthly, GetDateFormatted(date)),
            _ => ChurchGlobalAllTime
        };
    }

    public static string GetStateKey(string stateId, RankingPeriod period = RankingPeriod.AllTime, DateTime? date = null)
    {
        return period switch
        {
            RankingPeriod.AllTime => string.Format(ChurchStateAllTime, stateId),
            RankingPeriod.Monthly => string.Format(ChurchStateMonthly, stateId, GetDateFormatted(date)),
            _ => string.Format(ChurchStateAllTime, stateId)
        };
    }

    public static string GetAreaKey(string stateId, string areaId, RankingPeriod period = RankingPeriod.AllTime, DateTime? date = null)
    {
        return period switch
        {
            RankingPeriod.AllTime => string.Format(ChurchAreaAllTime, stateId, areaId),
            RankingPeriod.Monthly => string.Format(ChurchAreaMonthly, stateId, areaId, GetDateFormatted(date)),
            _ => string.Format(ChurchAreaAllTime, stateId, areaId)
        };
    }

    public static string GetBlocoKey(string stateId, string areaId, string blocoId, RankingPeriod period = RankingPeriod.AllTime, DateTime? date = null)
    {
        return period switch
        {
            RankingPeriod.AllTime => string.Format(ChurchBlocoAllTime, stateId, areaId, blocoId),
            RankingPeriod.Monthly => string.Format(ChurchBlocoMonthly, stateId, areaId, blocoId, GetDateFormatted(date)),
            _ => string.Format(ChurchBlocoAllTime, stateId, areaId, blocoId)
        };
    }

    public static string GetKeyMontlyByFilterParams(ChurchLeaderboardFilterParams filterParams)
    {
        var period = RankingPeriod.Monthly;
        var date = filterParams.Date;

        return filterParams.ChurchType switch
        {
            ChurchType.Global => GetGlobalKeyByPeriod(period, date),
            ChurchType.State => GetStateKey(filterParams.StateId, period, date),
            ChurchType.Area => GetAreaKey(filterParams.StateId, filterParams.AreaId!, period, date),
            ChurchType.Region => GetBlocoKey(filterParams.StateId, filterParams.AreaId!, filterParams.RegionId!, period, date),
            _ => GetGlobalKeyByPeriod(period, date)
        };
    }
}
