using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace backend.Controllers;
[ApiController]
[Route("api/[controller]")]
public class VoteController:ControllerBase
{
     private readonly IMongoCollection<PollOption> _options;
        // ASP.NET automatically injects the IMongoDatabase registered in Program.cs
    public VoteController(IMongoDatabase database)
    {
        _options = database.GetCollection<PollOption>("options");
    }
    //Send your vote to poll id 
    [HttpPost("{id}")] // POST /api/vote/id
    public async Task<IActionResult> AddVote(string id)
    {
        
        if (!ObjectId.TryParse(id, out _))
        {
            return BadRequest(new { error = "Invalid Option ID format" });
        }

        var filter = Builders<PollOption>.Filter.Eq(opt => opt.Id, id);
        var update = Builders<PollOption>.Update.Inc(opt => opt.Votes, 1);

        var result = await _options.UpdateOneAsync(filter, update);

        if (result.MatchedCount == 0)
        {
            return NotFound(new { error = "Poll option not found" });
        }

        return Ok(new
        {
            recordedBy = Environment.MachineName
        });
    }
}