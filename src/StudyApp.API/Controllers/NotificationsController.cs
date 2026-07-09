using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;

namespace StudyApp.API.Controllers;

[Authorize]
public class NotificationsController : ApiControllerBase
{
    [HttpPost("register")]
    public IActionResult RegisterDevice(NotificationRegistrationDto dto)
    {
        return Ok(new { message = "Device registered.", token = dto.Token });
    }

    [HttpPost("settings")]
    public IActionResult UpdateSettings(NotificationSettingsDto dto)
    {
        return Ok(dto);
    }

    [HttpGet("settings")]
    public IActionResult GetSettings()
    {
        return Ok(new NotificationSettingsDto
        {
            TaskReminders = true,
            ClassReminders = true,
            GradeUpdates = true,
            StudyReminders = true
        });
    }
}
