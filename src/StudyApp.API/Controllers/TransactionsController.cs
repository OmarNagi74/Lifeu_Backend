using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;
using StudyApp.Application.Interfaces;

namespace StudyApp.API.Controllers;

[Authorize]
public class TransactionsController : ApiControllerBase
{
    private readonly IStudyService _studyService;

    public TransactionsController(IStudyService studyService)
    {
        _studyService = studyService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FinanceTransactionDto>>> GetTransactions()
    {
        var transactions = await _studyService.GetAllTransactionsAsync();
        return Ok(transactions);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FinanceTransactionDto>> GetTransaction(int id)
    {
        var transaction = await _studyService.GetTransactionByIdAsync(id);
        if (transaction == null) return NotFound();
        return Ok(transaction);
    }

    [HttpPost]
    public async Task<ActionResult<FinanceTransactionDto>> CreateTransaction(CreateFinanceTransactionDto dto)
    {
        var created = await _studyService.CreateTransactionAsync(dto);
        return CreatedAtAction(nameof(GetTransaction), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTransaction(int id, FinanceTransactionDto dto)
    {
        try
        {
            await _studyService.UpdateTransactionAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTransaction(int id)
    {
        await _studyService.DeleteTransactionAsync(id);
        return NoContent();
    }

    [HttpGet("category/{category}")]
    public async Task<ActionResult<IReadOnlyList<FinanceTransactionDto>>> GetTransactionsByCategory(string category)
    {
        var transactions = await _studyService.GetAllTransactionsAsync();
        var filtered = transactions.Where(t => string.Equals(t.Category, category, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(filtered);
    }
}
