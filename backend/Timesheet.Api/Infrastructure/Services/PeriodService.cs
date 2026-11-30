using MongoDB.Driver;
using Timesheet.Api.Models;

namespace Timesheet.Api.Infrastructure.Services;

public class PeriodService : IPeriodService
{
    private readonly IMongoCollection<ClosedPeriod> _closedPeriods;

    public PeriodService(IMongoDatabase database)
    {
        _closedPeriods = database.GetCollection<ClosedPeriod>("closed_periods");
    }

    public async Task<bool> IsPeriodClosedAsync(int year, int month, CancellationToken ct)
    {
        var filter = Builders<ClosedPeriod>.Filter.And(
            Builders<ClosedPeriod>.Filter.Eq(p => p.Year, year),
            Builders<ClosedPeriod>.Filter.Eq(p => p.Month, month));

        var count = await _closedPeriods.CountDocumentsAsync(filter, new CountOptions(), ct);
        return count > 0;
    }
}