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
        var period = await _closedPeriods
            .Find(p => p.Year == year && p.Month == month)
            .FirstOrDefaultAsync(ct);
        return period != null;
    }
}