using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;

namespace StudyApp.API.Controllers;

[Authorize]
public class TasksController : ApiControllerBase
{
    private readonly IStudyService _studyService;

    public TasksController(IStudyService studyService)
    {
        _studyService = studyService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudyTaskDto>>> GetTasks()
    {
        var tasks = await _studyService.GetAllTasksAsync();
        return Ok(tasks);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudyTaskDto>> GetTask(int id)
    {
        var task = await _studyService.GetTaskByIdAsync(id);
        if (task == null) return NotFound();
        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<StudyTaskDto>> CreateTask(CreateStudyTaskDto dto)
    {
        var created = await _studyService.CreateTaskAsync(dto);
        return CreatedAtAction(nameof(GetTask), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTask(int id, StudyTaskDto dto)
    {
        try
        {
            await _studyService.UpdateTaskAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        await _studyService.DeleteTaskAsync(id);
        return NoContent();
    }

    [HttpGet("category/{category}")]
    public async Task<ActionResult<IReadOnlyList<StudyTaskDto>>> GetTasksByCategory(string category)
    {
        var tasks = await _studyService.GetAllTasksAsync();
        var filtered = tasks.Where(t => string.Equals(t.Category, category, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(filtered);
    }
}
