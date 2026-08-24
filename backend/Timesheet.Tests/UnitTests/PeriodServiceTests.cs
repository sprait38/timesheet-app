using Xunit;
using Moq;
using MongoDB.Driver;
using Timesheet.Api.Models;
using Timesheet.Api.Infrastructure.Services;
using System.Linq.Expressions;
using System.Threading;

namespace Timesheet.Tests.UnitTests;

public class PeriodServiceTests
{
    [Fact]
    public async Task IsPeriodClosedAsync_WhenClosed_ReturnsTrue()
    {
        // Arrange
        var mockCollection = new Mock<IMongoCollection<ClosedPeriod>>();
        var cursorMock = new Mock<IAsyncCursor<ClosedPeriod>>();
        cursorMock.Setup(c => c.Current).Returns(new List<ClosedPeriod> { new ClosedPeriod() });
        cursorMock.SetupSequence(c => c.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        mockCollection
            .Setup(c => c.FindAsync(
                It.IsAny<FilterDefinition<ClosedPeriod>>(),
                It.IsAny<FindOptions<ClosedPeriod, ClosedPeriod>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(cursorMock.Object);

        var databaseMock = new Mock<IMongoDatabase>();
        databaseMock.Setup(d => d.GetCollection<ClosedPeriod>("closed_periods")).Returns(mockCollection.Object);

        var service = new PeriodService(databaseMock.Object);
        var result = await service.IsPeriodClosedAsync(2026, 2, CancellationToken.None);
        Assert.True(result);
    }

    [Fact]
    public async Task IsPeriodClosedAsync_WhenNotClosed_ReturnsFalse()
    {
        // Arrange
        var mockCollection = new Mock<IMongoCollection<ClosedPeriod>>();
        var cursorMock = new Mock<IAsyncCursor<ClosedPeriod>>();
        cursorMock.Setup(c => c.Current).Returns(new List<ClosedPeriod>());
        cursorMock.SetupSequence(c => c.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        mockCollection
            .Setup(c => c.FindAsync(
                It.IsAny<FilterDefinition<ClosedPeriod>>(),
                It.IsAny<FindOptions<ClosedPeriod, ClosedPeriod>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(cursorMock.Object);

        var databaseMock = new Mock<IMongoDatabase>();
        databaseMock.Setup(d => d.GetCollection<ClosedPeriod>("closed_periods")).Returns(mockCollection.Object);

        var service = new PeriodService(databaseMock.Object);
        var result = await service.IsPeriodClosedAsync(2026, 2, CancellationToken.None);
        Assert.False(result);
    }
}