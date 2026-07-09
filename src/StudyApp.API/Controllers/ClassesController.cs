using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;

namespace StudyApp.API.Controllers;

[Authorize]
public class ClassesController : ApiControllerBase
{
    private readonly IStudyService _studyService;

    public ClassesController(IStudyService studyService)
    {
        _studyService = studyService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClassEventDto>>> GetClasses()
    {
        var classes = await _studyService.GetAllClassesAsync();
        return Ok(classes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassEventDto>> GetClass(int id)
    {
        var classEvent = await _studyService.GetClassByIdAsync(id);
        if (classEvent == null) return NotFound();
        return Ok(classEvent);
    }

    [HttpPost]
    public async Task<ActionResult<ClassEventDto>> CreateClass(CreateClassEventDto dto)
    {
        var created = await _studyService.CreateClassAsync(dto);
        return CreatedAtAction(nameof(GetClass), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateClass(int id, ClassEventDto dto)
    {
        try
        {
            await _studyService.UpdateClassAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteClass(int id)
    {
        await _studyService.DeleteClassAsync(id);
        return NoContent();
    }

    [HttpGet("day/{dayOfWeek}")]
    public async Task<ActionResult<IReadOnlyList<ClassEventDto>>> GetClassesByDay(string dayOfWeek)
    {
        var classes = await _studyService.GetAllClassesAsync();
        var filtered = classes.Where(c => string.Equals(c.DayOfWeek, dayOfWeek, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(filtered);
    }
}
