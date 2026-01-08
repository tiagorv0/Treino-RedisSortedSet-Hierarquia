namespace RedisSortedSet.Models;

public class CreateLeaderboard
{
    public required string UserId { get; set; }
    public required string ChurchId { get; set; }
    public required string StateId { get; set; }
    public required string AreaId { get; set; }
    public required string RegionId { get; set; }
    public required double Points { get; set; }
    public DateTime? CreatedAt { get; set; }
}
