using MediatR;
using MongoDB.Driver;
using Timesheet.Api.Infrastructure.Filters;
using Timesheet.Api.Models;

namespace Timesheet.Api.Features.Periods.OpenPeriod;

public class OpenPeriodHandler : IRequestHandler<OpenPeriodCommand>
{
    private readonly IMongoCollection<ClosedPeriod> _closedPeriods;

    public OpenPeriodHandler(IMongoDatabase database)
    {
        _closedPeriods = database.GetCollection<ClosedPeriod>("closed_periods");
    }

    public async Task Handle(OpenPeriodCommand request, CancellationToken ct)
    {
        var result = await _closedPeriods
            .DeleteOneAsync(p => p.Year == request.Year && p.Month == request.Month, ct);
        if (result.DeletedCount == 0)
            throw new NotFoundException("Период не был закрыт");
    }
}