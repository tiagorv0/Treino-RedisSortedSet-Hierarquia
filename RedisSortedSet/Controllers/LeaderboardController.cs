using Microsoft.AspNetCore.Mvc;
using RedisSortedSet.Models;
using RedisSortedSet.Repository;

namespace RedisSortedSet.Controllers;

[ApiController]
[Route("api/v1/")]
public class LeaderboardController(ILeaderboardRepository leaderboardRepository) : ControllerBase
{
    [HttpGet("leaderboard/user-top-monthly")]
    public async Task<IActionResult> GetUserTopLeaderboard([FromQuery] DateTime createdAt, [FromQuery] int limit = 10)
    {
        var topRankings = await leaderboardRepository.GetTopUserMonthlyRankAsync(createdAt, limit);
        return Ok(topRankings);
    }

    [HttpGet("leaderboard/church-top-monthly")]
    public async Task<IActionResult> GetChurchTopLeaderboard([FromQuery] ChurchLeaderboardFilterParams filterParams)
    {
        filterParams.Validate();

        var topRankings = await leaderboardRepository.GetTopChurchMonthlyRankAsync(filterParams);
        return Ok(topRankings);
    }

    [HttpPost("leaderboard/update")]
    public async Task<IActionResult> UpdateLeaderboard([FromBody] CreateLeaderboard request)
    {
        await leaderboardRepository.UpdateMemberPointsAsync(request);
        return Ok(new { Message = "Leaderboard updated successfully." });
    }

    [HttpGet("leaderboard/position/{userId}")]
    public async Task<IActionResult> GetUserPosition(string userId)
    {
        var position = await leaderboardRepository.GetUserPositionAsync(userId);
        if (position.HasValue)
        {
            return Ok(new { UserId = userId, Position = position.Value });
        }
        return NotFound(new { Message = "User not found in the leaderboard." });
    }
}
