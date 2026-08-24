using MediatR;
using MongoDB.Driver;
using Timesheet.Api.Infrastructure.Filters;
using Timesheet.Api.Infrastructure.Services;
using Timesheet.Api.Models;

namespace Timesheet.Api.Features.TimeEntries.DeleteTimeEntry;

public class DeleteTimeEntryHandler : IRequestHandler<DeleteTimeEntryCommand>
{
    private readonly IMongoCollection<TimeEntry> _timeEntries;
    private readonly IPeriodService _periodService;

    public DeleteTimeEntryHandler(IMongoDatabase database, IPeriodService periodService)
    {
        _timeEntries = database.GetCollection<TimeEntry>("time_entries");
        _periodService = periodService;
    }

    public async Task Handle(DeleteTimeEntryCommand request, CancellationToken ct)
    {
        // Находим запись, чтобы проверить дату
        var entry = await _timeEntries.Find(e => e.Id == request.Id).FirstOrDefaultAsync(ct);
        if (entry == null)
            throw new NotFoundException("Запись не найдена");

        // Проверка закрытого периода
        if (await _periodService.IsPeriodClosedAsync(entry.Date.Year, entry.Date.Month, ct))
            throw new BusinessException("Период закрыт для редактирования");

        var result = await _timeEntries.DeleteOneAsync(e => e.Id == request.Id, ct);
        if (result.DeletedCount == 0)
            throw new NotFoundException("Запись не найдена");
    }
}