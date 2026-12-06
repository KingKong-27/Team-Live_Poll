
using MongoDB.Bson;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// 1. Read MongoDB connection string from environment variable (with local fallback)
var mongoUri = Environment.GetEnvironmentVariable("MONGO_URL") ?? "mongodb://localhost:27017";
var mongoClient = new MongoClient(mongoUri);

//Strict back-up conditions 
var dbName = Environment.GetEnvironmentVariable("MONGO_DB") 
    ?? throw new InvalidOperationException("MONGO_DB environment variable is missing. ${                                                                                                                                                                                                            }");

var database = mongoClient.GetDatabase(dbName);
var optionsCollection = database.GetCollection<PollOption>("options");


// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<IMongoDatabase>(database);
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();





// 2. Seed initial poll options on startup (with retry loop for container boot order)
for (int attempt = 1; attempt <= 10; attempt++)
{
    try
    {
        var existingCount = await optionsCollection.CountDocumentsAsync(FilterDefinition<PollOption>.Empty);
        if (existingCount == 0)
        {
            var initialOptions = new List<PollOption>
            {
                new PollOption { Name = "C# + .NET", Votes = 0 },
                new PollOption { Name = "Node.js + Express", Votes = 0 },
                new PollOption { Name = "Python + FastAPI", Votes = 0 }
            };
            await optionsCollection.InsertManyAsync(initialOptions);
        }
        break; // Exit retry loop once MongoDB responds
    }
    catch
    {
        Console.WriteLine($"Waiting for MongoDB (attempt {attempt}/10)...");
        await Task.Delay(2000); // Wait 2 seconds before retrying if MongoDB is still booting
    }
}
// // GET endpoint to fetch poll options and server container ID
// app.MapGet("/api/poll", async () =>
// {
//     var options = await optionsCollection.Find(FilterDefinition<PollOption>.Empty).ToListAsync();
//     return Results.Ok(new
//     {
//         options,
//         servedBy = Environment.MachineName
//     });
// });

// app.MapPost("/api/vote/{id}", async (string id) =>
// {
//     if (!ObjectId.TryParse(id, out _))
//     {
//         return Results.BadRequest(new { error = "Invalid Option ID format" });
//     }

//     var filter = Builders<PollOption>.Filter.Eq(opt => opt.Id, id);
//     var update = Builders<PollOption>.Update.Inc(opt => opt.Votes, 1);

//     var result = await optionsCollection.UpdateOneAsync(filter, update);

//     if (result.MatchedCount == 0)
//     {
//         return Results.NotFound(new { error = "Poll option not found" });
//     }

//     return Results.Ok(new
//     {
//         recordedBy = Environment.MachineName
//     });
// });

var app = builder.Build();
app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 6. Listen on all network interfaces inside the container on port 5000
app.Run("http://0.0.0.0:5000");

// ==============================================================================
// DATA MODEL: Maps C# object properties to MongoDB BSON fields
// ==============================================================================

