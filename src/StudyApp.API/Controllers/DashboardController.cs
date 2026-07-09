using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;

namespace StudyApp.API.Controllers;

[Authorize]
public class DashboardController : ApiControllerBase
{
    private readonly IStudyService _studyService;

    public DashboardController(IStudyService studyService)
    {
        _studyService = studyService;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDto>> GetStats()
    {
        var tasks = await _studyService.GetAllTasksAsync();
        var classes = await _studyService.GetAllClassesAsync();

        var stats = new DashboardStatsDto
        {
            TotalTasks = tasks.Count,
            CompletedTasks = tasks.Count(t => t.IsCompleted),
            TotalClasses = classes.Count,
            CurrentGpa = 3.5,
            TotalStudyHours = tasks.Count * 2.0,
            UpcomingDeadlines = tasks.Count(t => !t.IsCompleted)
        };

        return Ok(stats);
    }
}
