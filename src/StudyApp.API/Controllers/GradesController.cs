using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;

namespace StudyApp.API.Controllers;

[Authorize]
public class GradesController : ApiControllerBase
{
    private readonly IStudyService _studyService;

    public GradesController(IStudyService studyService)
    {
        _studyService = studyService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseGradeDto>>> GetGrades()
    {
        var grades = await _studyService.GetAllGradesAsync();
        return Ok(grades);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseGradeDto>> GetGrade(int id)
    {
        var grade = await _studyService.GetGradeByIdAsync(id);
        if (grade == null) return NotFound();
        return Ok(grade);
    }

    [HttpPost]
    public async Task<ActionResult<CourseGradeDto>> CreateGrade(CreateCourseGradeDto dto)
    {
        var created = await _studyService.CreateGradeAsync(dto);
        return CreatedAtAction(nameof(GetGrade), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateGrade(int id, CourseGradeDto dto)
    {
        try
        {
            await _studyService.UpdateGradeAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteGrade(int id)
    {
        await _studyService.DeleteGradeAsync(id);
        return NoContent();
    }

    [HttpGet("term/{term}")]
    public async Task<ActionResult<IReadOnlyList<CourseGradeDto>>> GetGradesByTerm(string term)
    {
        var grades = await _studyService.GetAllGradesAsync();
        var filtered = grades.Where(g => string.Equals(g.Term, term, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(filtered);
    }
}
