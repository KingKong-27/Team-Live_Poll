using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace backend.Controllers;
[Route("api/[controller]")]
public class PollController : ControllerBase
{
    private readonly IMongoCollection<PollOption> _options;

    public PollController(IMongoDatabase database)
    {
        _options = database.GetCollection<PollOption>("options");
    }

    [HttpGet] // GET /api/polls
    public async Task<IActionResult> GetAll()
    {
        var options = await _options.Find(_ => true).ToListAsync();

        Console.WriteLine("this is options ",   options);
        return Ok(new
        {
            options,
            servedBy = Environment.MachineName
        });

    }

    [HttpPost] // POST /api/polls
    public async Task<IActionResult> Create(PollOption option)
    {
        await _options.InsertOneAsync(option);
        return Ok(option);
    }
}
