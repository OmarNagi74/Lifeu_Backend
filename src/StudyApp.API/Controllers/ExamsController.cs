using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;

namespace StudyApp.API.Controllers;

[Authorize]
public class ExamsController : ApiControllerBase
{
    private readonly IStudyService _studyService;

    public ExamsController(IStudyService studyService)
    {
        _studyService = studyService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ExamDto>>> GetExams()
    {
        var exams = await _studyService.GetAllExamsAsync();
        return Ok(exams);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExamDto>> GetExam(int id)
    {
        var exam = await _studyService.GetExamByIdAsync(id);
        if (exam == null) return NotFound();
        return Ok(exam);
    }

    [HttpPost]
    public async Task<ActionResult<ExamDto>> CreateExam(CreateExamDto dto)
    {
        var created = await _studyService.CreateExamAsync(dto);
        return CreatedAtAction(nameof(GetExam), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateExam(int id, ExamDto dto)
    {
        try
        {
            await _studyService.UpdateExamAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteExam(int id)
    {
        await _studyService.DeleteExamAsync(id);
        return NoContent();
    }
}
