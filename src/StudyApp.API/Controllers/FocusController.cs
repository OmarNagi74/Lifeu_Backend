using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;

namespace StudyApp.API.Controllers;

[Authorize]
public class FocusController : ApiControllerBase
{
    [HttpGet("history")]
    public IActionResult GetHistory()
    {
        return Ok(new[]
        {
            new FocusSessionDto
            {
                Id = 1,
                Duration = 25,
                Type = "completed",
                CompletedAt = DateTimeOffset.UtcNow.AddHours(-1).ToString("o")
            }
        });
    }

    [HttpPost("sessions")]
    public IActionResult CreateSession(CreateFocusSessionDto dto)
    {
        var session = new FocusSessionDto
        {
            Id = new Random().Next(1, 10000),
            Duration = dto.Duration,
            Type = dto.Type,
            CompletedAt = DateTimeOffset.UtcNow.ToString("o")
        };
        return CreatedAtAction(nameof(GetHistory), new { id = session.Id }, session);
    }

    [HttpGet("stats")]
    public IActionResult GetStats()
    {
        return Ok(new FocusStatsDto
        {
            TotalSessions = 1,
            TotalMinutes = 25,
            AverageSessionLength = 25,
            CurrentStreak = 1
        });
    }
}
