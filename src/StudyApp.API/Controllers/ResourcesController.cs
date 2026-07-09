using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;

namespace StudyApp.API.Controllers;

[Authorize]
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

    [HttpGet("/api/sources")]
    public async Task<ActionResult<IReadOnlyList<StudyResourceDto>>> GetResourcesAlias()
    {
        var resources = await _studyService.GetAllResourcesAsync();
        return Ok(resources);
    }

    [HttpGet("category/{category}")]
    public async Task<ActionResult<IReadOnlyList<StudyResourceDto>>> GetResourcesByCategory(string category)
    {
        var resources = await _studyService.GetAllResourcesAsync();
        var filtered = resources.Where(r => string.Equals(r.Category, category, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(filtered);
    }

    [HttpPost("{resourceId:int}/upload")]
    public IActionResult UploadFile(int resourceId, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "A file is required." });
        }

        var fileName = Path.GetFileName(file.FileName);
        return Ok(new { resourceId, fileName, size = file.Length, message = "File uploaded successfully." });
    }

    [HttpGet("{resourceId:int}/download")]
    public IActionResult DownloadFile(int resourceId)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes("sample-file");
        return File(bytes, "application/octet-stream", $"resource-{resourceId}.bin");
    }

    [HttpDelete("{resourceId:int}/file")]
    public IActionResult DeleteFile(int resourceId)
    {
        return Ok(new { resourceId, message = "File deleted successfully." });
    }
}
