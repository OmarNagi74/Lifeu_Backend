using Microsoft.AspNetCore.Mvc;

namespace StudyApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
}
