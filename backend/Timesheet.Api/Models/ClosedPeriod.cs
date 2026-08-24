using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Timesheet.Api.Models;

public class ClosedPeriod
{
    [BsonId]
    public string? Id { get; set; }

    public int Year { get; set; }
    public int Month { get; set; }
    public DateTime ClosedAt { get; set; }
    public string ClosedBy { get; set; } = null!;
}