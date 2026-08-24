using MediatR;
using MongoDB.Driver;
using Timesheet.Api.Infrastructure.Filters;
using Timesheet.Api.Models;

namespace Timesheet.Api.Features.Periods.ClosePeriod;

public class ClosePeriodHandler : IRequestHandler<ClosePeriodCommand>
{
    private readonly IMongoCollection<ClosedPeriod> _closedPeriods;

    public ClosePeriodHandler(IMongoDatabase database)
    {
        _closedPeriods = database.GetCollection<ClosedPeriod>("closed_periods");
    }

    public async Task Handle(ClosePeriodCommand request, CancellationToken ct)
    {
        var existing = await _closedPeriods
            .Find(p => p.Year == request.Year && p.Month == request.Month)
            .FirstOrDefaultAsync(ct);
        if (existing != null)
            throw new BusinessException("Период уже закрыт");

        var period = new ClosedPeriod
        {
            Year = request.Year,
            Month = request.Month,
            ClosedAt = DateTime.UtcNow,
            ClosedBy = "system"
        };
        await _closedPeriods.InsertOneAsync(period, cancellationToken: ct);
    }
}