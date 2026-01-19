using MongoDB.Bson.Serialization.Attributes;

namespace Stock.Api.Models;

public class Stock
{
    [BsonId]
    [BsonGuidRepresentation(MongoDB.Bson.GuidRepresentation.CSharpLegacy)]
    [BsonElement(Order = 0)]
    public Guid Id { get; set; }

    [BsonRepresentation(MongoDB.Bson.BsonType.String)]
    [BsonElement(Order = 1)]
    public string ProductId { get; set; }

    [BsonRepresentation(MongoDB.Bson.BsonType.Int32)]
    [BsonElement(Order = 2)]
    public int Quantity { get; set; }

    [BsonRepresentation(MongoDB.Bson.BsonType.DateTime)]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [BsonElement(Order = 3)]
    public DateTime CreatedDate { get; set; }
}