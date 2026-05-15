using FluentAssertions;
using System.Net;

namespace Triad.Io.Api.Tests;

public sealed class RoleAuthorizationContractTests(ApiTestFixture fixture) : IClassFixture<ApiTestFixture>
{
    [Fact]
    public async Task TenantAdmin_CanAccess_AdminOnlyEndpoints_ViaLegacyRoleAlias()
    {
        // BillingController endpoints require Roles="Admin".
        // The seeded user in ApiTestFixture is TenantAdmin, and JwtTokenService adds "Admin" as a legacy alias.
        // We expect to pass authorization and fail later due to missing Stripe secrets (503), not 403.

        var response = await fixture.AuthenticatedClient.GetAsync("/api/billing/portal");

        response.StatusCode.Should().NotBe(HttpStatusCode.Forbidden);
        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
    }
}

