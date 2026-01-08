namespace RedisSortedSet.Models;

public class RankingEntry
{
    public string Id { get; set; }
    public double Score { get; set; }
    public int Position { get; set; }
}
