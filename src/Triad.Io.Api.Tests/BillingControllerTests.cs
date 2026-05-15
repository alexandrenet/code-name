using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using System.Security.Claims;
using System.Text;
using Triad.Io.Api.Controllers;
using Triad.Io.Api.Options;
using Triad.Io.Api.Services;
using Triad.Io.Api.Tests.TestDoubles;

namespace Triad.Io.Api.Tests;

public sealed class BillingControllerTests
{
    [Fact]
    public async Task CreateCheckout_ReturnsBadRequest_WhenPlanCodeMissing()
    {
        var controller = CreateController(accountId: "acc-1");

        var result = await controller.CreateCheckout(new CheckoutRequest(string.Empty));

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task CreatePortal_ReturnsUnauthorized_WhenAccountIdMissing()
    {
        var controller = CreateController(accountId: null);

        var result = await controller.CreatePortal();

        result.Should().BeOfType<UnauthorizedResult>();
    }

    [Fact]
    public async Task Webhook_ReturnsBadRequest_WhenStripeSignatureMissing()
    {
        var controller = CreateController(accountId: "acc-1");
        var ctx = controller.ControllerContext.HttpContext;
        ctx.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{}"));
        ctx.Request.Headers.Remove("Stripe-Signature");

        var result = await controller.Webhook();

        var objectResult = result.Should().BeOfType<ObjectResult>().Subject;
        objectResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    private static BillingController CreateController(string? accountId)
    {
        var database = MongoTestHelpers.CreateDatabaseMock();
        var context = MongoTestHelpers.CreateContext(database.Object);

        // Missing secret => deterministic error paths in StripeService without external calls.
        var stripeOptions = Microsoft.Extensions.Options.Options.Create(new StripeOptions
        {
            SecretKey = "",
            WebhookSecret = ""
        });

        var stripe = new StripeService(stripeOptions, context, new MemoryCache(new MemoryCacheOptions()), NullLogger<StripeService>.Instance);
        var config = new ConfigurationBuilder().AddInMemoryCollection().Build();

        var controller = new BillingController(stripe, config)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

        if (!string.IsNullOrWhiteSpace(accountId))
        {
            controller.ControllerContext.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim("account_id", accountId),
                new Claim(ClaimTypes.Role, "Admin")
            ], "test"));
        }

        return controller;
    }
}

