using RedisSortedSet.Enum;

namespace RedisSortedSet.Models;

public class ChurchLeaderboardFilterParams
{
    public required ChurchType ChurchType { get; set; }
    public DateTime? Date { get; set; }
    public required string StateId { get; set; }
    public string? AreaId { get; set; }
    public string? RegionId { get; set; }
    public int Limit { get; set; } = 10;

    public void Validate()
    {
        if (ChurchType != ChurchType.Global &&
            string.IsNullOrEmpty(StateId))
        {
            throw new ArgumentException("StateId is required for non-global church types.");
        }
        if ((ChurchType == ChurchType.Area || ChurchType == ChurchType.Region) &&
            string.IsNullOrEmpty(AreaId))
        {
            throw new ArgumentException("AreaId is required for Area and Region church types.");
        }
        if (ChurchType == ChurchType.Region &&
            string.IsNullOrEmpty(RegionId))
        {
            throw new ArgumentException("RegionId is required for Region church type.");
        }
    }
}
