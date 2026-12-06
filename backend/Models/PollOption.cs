using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class PollOption
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("votes")]
    public int Votes { get; set; }
}