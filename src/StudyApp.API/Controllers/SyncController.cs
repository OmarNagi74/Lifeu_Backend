using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;

namespace StudyApp.API.Controllers;

[Authorize]
public class SyncController : ApiControllerBase
{
    [HttpGet("delta")]
    public IActionResult GetDelta([FromQuery] string since)
    {
        return Ok(new SyncDeltaDto
        {
            Tasks = new List<object>(),
            Classes = new List<object>(),
            Notes = new List<object>(),
            Grades = new List<object>(),
            Resources = new List<object>(),
            Transactions = new List<object>(),
            ServerTimestamp = DateTimeOffset.UtcNow.ToString("o")
        });
    }

    [HttpPost("batch")]
    public IActionResult BatchUpload(SyncBatchRequestDto dto)
    {
        var count = (dto.Tasks?.Count ?? 0) +
                    (dto.Classes?.Count ?? 0) +
                    (dto.Notes?.Count ?? 0) +
                    (dto.Grades?.Count ?? 0) +
                    (dto.Resources?.Count ?? 0) +
                    (dto.Transactions?.Count ?? 0);

        return Ok(new SyncBatchResponseDto
        {
            SyncedCount = count,
            ServerTimestamp = DateTimeOffset.UtcNow.ToString("o")
        });
    }
}
