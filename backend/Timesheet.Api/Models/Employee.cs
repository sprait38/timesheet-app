using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Timesheet.Api.Models;

public class Employee
{
    [BsonId]
    public string? Id { get; set; }

    public string Name { get; set; } = null!;
    public string Department { get; set; } = null!;
    public List<Rate> Rates { get; set; } = new();
}