using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;

namespace StudyApp.API.Controllers;

[Authorize]
public class NotesController : ApiControllerBase
{
    private readonly IStudyService _studyService;

    public NotesController(IStudyService studyService)
    {
        _studyService = studyService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudyNoteDto>>> GetNotes()
    {
        var notes = await _studyService.GetAllNotesAsync();
        return Ok(notes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudyNoteDto>> GetNote(int id)
    {
        var note = await _studyService.GetNoteByIdAsync(id);
        if (note == null) return NotFound();
        return Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<StudyNoteDto>> CreateNote(CreateStudyNoteDto dto)
    {
        var created = await _studyService.CreateNoteAsync(dto);
        return CreatedAtAction(nameof(GetNote), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateNote(int id, StudyNoteDto dto)
    {
        try
        {
            await _studyService.UpdateNoteAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteNote(int id)
    {
        await _studyService.DeleteNoteAsync(id);
        return NoContent();
    }

    [HttpGet("course/{courseName}")]
    public async Task<ActionResult<IReadOnlyList<StudyNoteDto>>> GetNotesByCourse(string courseName)
    {
        var notes = await _studyService.GetAllNotesAsync();
        var filtered = notes.Where(n => string.Equals(n.CourseName, courseName, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(filtered);
    }
}
