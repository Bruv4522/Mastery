using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mastery.Data;
using Mastery.Topic;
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

    [HttpPost("create")]
    public async Task<IActionResult> create([FromBody] TopicReq topic)
    {
        await context.Topics.AddAsync(new TopicT
        {
            Name = topic.name,
            SkillLevelOutOfHundred = 0
        });

        await context.SaveChangesAsync();

        return Ok(new
        {
            message = $"Successfully created new topic called {topic.name}"
        });
    }
}

public record TopicReq(string name);