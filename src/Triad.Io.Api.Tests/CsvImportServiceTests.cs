using FluentAssertions;
using Moq;
using Triad.Io.Api.Exceptions;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Api.Options;
using Triad.Io.Api.Services;
using Triad.Io.Api.Tests.TestDoubles;
using Triad.Io.Domain.Crm;
using MongoDB.Driver;

namespace Triad.Io.Api.Tests;

public sealed class CsvImportServiceTests
{
    [Fact]
    public async Task ImportContactsAsync_EnforcesPlanLimit_ViaCrmContactService()
    {
        var database = MongoTestHelpers.CreateDatabaseMock();
        var contactCollection = MongoTestHelpers.CreateCollectionMock<Contact>();
        var usersCollection = MongoTestHelpers.CreateCollectionMock<Triad.Io.Domain.Security.UserAccount>();

        // Existing = 1 contact already in tenant.
        contactCollection
            .Setup(c => c.CountDocumentsAsync(
                It.IsAny<FilterDefinition<Contact>>(),
                It.IsAny<CountOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        database.SetupCollection("crm_contacts", contactCollection);
        database.SetupCollection("users", usersCollection);

        var context = MongoTestHelpers.CreateContext(database.Object);

        var planLimit = new Mock<IPlanLimitService>();
        planLimit.Setup(x => x.GetLimitsAsync("acc-1")).ReturnsAsync(new PlanLimits("Basic", 1, 3, false, false, false));

        var pusher = new Mock<INotificationPusher>();

        var contactService = new CrmContactService(context, planLimit.Object, pusher.Object);
        var importService = new CsvImportService(context, contactService);

        var csv = "Name,Email\nJohn,john@x.com\n";
        await using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(csv));

        var act = async () => await importService.ImportContactsAsync("acc-1", stream);

        await act.Should().ThrowAsync<PlanLimitExceededException>();
    }
}
