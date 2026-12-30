using Microsoft.AspNetCore.Mvc;
using Mastery.Services;

namespace Mastery.Controllers;

[Route("")]
[ApiController]
public class HomeController(GroqService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> home(CancellationToken cancellationToken)
    {
        var result = service.GenerateAsync(
            "Hello!",
            cancellationToken
        );

        return Ok( new { message = result.Result } );
    }
}