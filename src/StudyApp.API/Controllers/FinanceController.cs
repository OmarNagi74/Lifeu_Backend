using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyApp.Application.DTOs;

namespace StudyApp.API.Controllers;

[Authorize]
public class FinanceController : ApiControllerBase
{
    [HttpGet("summary")]
    public IActionResult GetSummary()
    {
        return Ok(new FinanceSummaryDto
        {
            TotalIncome = 1500,
            TotalExpenses = 725,
            Balance = 775,
            BudgetStatus = "Your spending is within budget."
        });
    }
}
