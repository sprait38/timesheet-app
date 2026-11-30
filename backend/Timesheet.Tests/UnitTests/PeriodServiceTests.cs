using Xunit;
using Moq;
using MongoDB.Driver;
using Timesheet.Api.Models;
using Timesheet.Api.Infrastructure.Services;
using System.Threading;

namespace Timesheet.Tests.UnitTests;

public class PeriodServiceTests
{
    private static PeriodService CreateService(long closedCount)
    {
        var collectionMock = new Mock<IMongoCollection<ClosedPeriod>>();
        collectionMock
            .Setup(c => c.CountDocumentsAsync(
                It.IsAny<FilterDefinition<ClosedPeriod>>(),
                It.IsAny<CountOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(closedCount);

        var databaseMock = new Mock<IMongoDatabase>();
        databaseMock
            .Setup(d => d.GetCollection<ClosedPeriod>(
                "closed_periods", It.IsAny<MongoCollectionSettings>()))
            .Returns(collectionMock.Object);

        return new PeriodService(databaseMock.Object);
    }

    [Fact]
    public async Task IsPeriodClosedAsync_WhenClosed_ReturnsTrue()
    {
        var service = CreateService(1);

        var result = await service.IsPeriodClosedAsync(2026, 2, CancellationToken.None);

        Assert.True(result);
    }

    [Fact]
    public async Task IsPeriodClosedAsync_WhenNotClosed_ReturnsFalse()
    {
        var service = CreateService(0);

        var result = await service.IsPeriodClosedAsync(2026, 2, CancellationToken.None);

        Assert.False(result);
    }
}