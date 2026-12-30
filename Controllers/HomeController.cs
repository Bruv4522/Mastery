using Microsoft.AspNetCore.Mvc;
using Mastery.Services;

namespace Mastery.Controllers;

[Route("")]
[ApiController]
public class HomeController(GroqService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> home
    (
        [FromBody] AiReq req,
        CancellationToken cancellationToken
    )
    {
        var result = service.GenerateAsync(
            req.message,
            cancellationToken
        );

        return Ok( new { message = result.Result } );
    }
}

public record AiReq(string message);