using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace Triad.Io.Api.Tests;

public sealed class OnboardingTests(ApiTestFixture fixture) : IClassFixture<ApiTestFixture>
{
    [Fact]
    public async Task StartRegistration_ReturnsConflict_WhenEmailAlreadyInUse()
    {
        var response = await fixture.Client.PostAsJsonAsync("/api/onboarding/register/start", new
        {
            // Uses the seeded user e-mail from ApiTestFixture
            email = ApiTestFixture.TestEmail,
            fullName = "Any Name",
            phoneNumber = "+1 555 000 0000",
            countryCode = "US",
            documentType = "EIN",
            documentNumber = "12-3456789",
            culture = "en-US"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}

