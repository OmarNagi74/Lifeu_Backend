using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;

namespace StudyApp.API.Controllers;

[Authorize]
public class SubjectsController : ApiControllerBase
{
    private readonly IStudyService _studyService;

    public SubjectsController(IStudyService studyService)
    {
        _studyService = studyService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SubjectDto>>> GetSubjects()
    {
        var subjects = await _studyService.GetAllSubjectsAsync();
        return Ok(subjects);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SubjectDto>> GetSubject(int id)
    {
        var subject = await _studyService.GetSubjectByIdAsync(id);
        if (subject == null) return NotFound();
        return Ok(subject);
    }

    [HttpPost]
    public async Task<ActionResult<SubjectDto>> CreateSubject(CreateSubjectDto dto)
    {
        var created = await _studyService.CreateSubjectAsync(dto);
        return CreatedAtAction(nameof(GetSubject), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateSubject(int id, SubjectDto dto)
    {
        try
        {
            await _studyService.UpdateSubjectAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSubject(int id)
    {
        await _studyService.DeleteSubjectAsync(id);
        return NoContent();
    }
}
