using Xunit;
using Moq;
using Timesheet.Api.Infrastructure.Services;
using Timesheet.Api.Models;
using Timesheet.Api.Features.TimeEntries.CreateTimeEntry;
using MongoDB.Driver;
using System.Linq.Expressions;
using System.Threading;

namespace Timesheet.Tests.UnitTests;

public class TimeEntryServiceTests
{
    [Fact]
    public async Task Create_WhenNoRate_ThrowsBusinessException()
    {
        // Arrange
        var employee = new Employee { Id = "e1", Rates = new List<Rate>() };
        var command = new CreateTimeEntryCommand
        {
            EmployeeId = "e1",
            ProjectId = "p1",
            Date = DateTime.Today,
            Hours = 8
        };
        // Мокаем зависимости
        var rateServiceMock = new Mock<IEmployeeRateService>();
        rateServiceMock.Setup(r => r.GetRateForDate(It.IsAny<Employee>(), It.IsAny<DateTime>()))
            .Returns((decimal?)null);
        // ...
        var handler = new CreateTimeEntryHandler(/* зависимости */);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(command, CancellationToken.None));
    }

    // Другие тесты: лимит 24 часа, кратность, версия и т.д.
}