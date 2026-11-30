using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.IdGenerators;

namespace Timesheet.Api.Models;

public class Employee
{
    [BsonId(IdGenerator = typeof(StringObjectIdGenerator))]
    public string? Id { get; set; }

    public string Name { get; set; } = null!;
    public string Department { get; set; } = null!;
    public List<Rate> Rates { get; set; } = new();
}