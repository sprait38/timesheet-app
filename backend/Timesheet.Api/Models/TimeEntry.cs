using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.IdGenerators;

namespace Timesheet.Api.Models;

public class TimeEntry
{
    [BsonId(IdGenerator = typeof(StringObjectIdGenerator))]
    public string? Id { get; set; }

    public string EmployeeId { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public decimal Amount { get; set; }
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = null!;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public int Version { get; set; }
}