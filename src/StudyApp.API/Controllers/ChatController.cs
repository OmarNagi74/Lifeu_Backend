using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;

namespace StudyApp.API.Controllers;

[Authorize]
public class ChatController : ApiControllerBase
{
    [HttpPost("message")]
    public IActionResult SendMessage(ChatMessageRequestDto dto)
    {
        var response = new ChatResponseDto
        {
            Id = 1,
            UserMessage = dto.Message,
            BotResponse = $"Echo: {dto.Message}",
            Timestamp = DateTimeOffset.UtcNow.ToString("o")
        };

        return Ok(response);
    }

    [HttpGet("history")]
    public IActionResult GetHistory()
    {
        return Ok(new[]
        {
            new ChatResponseDto
            {
                Id = 1,
                UserMessage = "Hello",
                BotResponse = "Welcome back!",
                Timestamp = DateTimeOffset.UtcNow.AddMinutes(-5).ToString("o")
            }
        });
    }

    [HttpDelete("history")]
    public IActionResult ClearHistory()
    {
        return Ok(new { message = "Chat history cleared." });
    }

    [HttpGet("prompts")]
    public IActionResult GetPrompts()
    {
        return Ok(new[]
        {
            new SystemPromptDto { Id = 1, Name = "Study Plan", Prompt = "Help me plan my study session." },
            new SystemPromptDto { Id = 2, Name = "Review", Prompt = "Quiz me on my notes." }
        });
    }
}
