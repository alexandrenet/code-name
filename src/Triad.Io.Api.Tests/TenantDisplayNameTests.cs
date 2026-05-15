using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace Triad.Io.Api.Tests;

public sealed class TenantDisplayNameTests(ApiTestFixture fixture) : IClassFixture<ApiTestFixture>
{
    [Fact]
    public async Task UpdateTenantDisplayName_UpdatesOverview_DisplayName()
    {
        var updateResponse = await fixture.AuthenticatedClient.PutAsJsonAsync("/api/admin/tenant/display-name", new
        {
            displayName = "My New Workspace"
        });

        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var overview = await fixture.AuthenticatedClient.GetAsync("/api/admin/tenant/overview");
        overview.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await overview.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        json.Should().NotBeNull();
        json!["displayName"].ToString().Should().Be("My New Workspace");
    }
}

