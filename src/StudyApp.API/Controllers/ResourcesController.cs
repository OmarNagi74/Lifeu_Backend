using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;

namespace StudyApp.API.Controllers;

public class ResourcesController : ApiControllerBase
{
    private readonly IStudyService _studyService;

    public ResourcesController(IStudyService studyService)
    {
        _studyService = studyService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudyResourceDto>>> GetResources()
    {
        var resources = await _studyService.GetAllResourcesAsync();
        return Ok(resources);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudyResourceDto>> GetResource(int id)
    {
        var resource = await _studyService.GetResourceByIdAsync(id);
        if (resource == null) return NotFound();
        return Ok(resource);
    }

    [HttpPost]
    public async Task<ActionResult<StudyResourceDto>> CreateResource(CreateStudyResourceDto dto)
    {
        var created = await _studyService.CreateResourceAsync(dto);
        return CreatedAtAction(nameof(GetResource), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateResource(int id, StudyResourceDto dto)
    {
        try
        {
            await _studyService.UpdateResourceAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteResource(int id)
    {
        await _studyService.DeleteResourceAsync(id);
        return NoContent();
    }
}
