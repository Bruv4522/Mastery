using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mastery.Data;
using Microsoft.EntityFrameworkCore;

namespace MyApp.Namespace;

[Route("topic")]
[ApiController]
public class TopicController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> topics()
    {
        var topics = await context.Topics.AsNoTracking().ToListAsync();
        return Ok(topics);
    }
}
