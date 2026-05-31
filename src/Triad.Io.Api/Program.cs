using System.Text;
using Triad.Io.Api.AI;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Api.Infrastructure.Security;
using Triad.Io.Api.Options;
using Triad.Io.Api.Security;
using Triad.Io.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<MongoOptions>(builder.Configuration.GetSection(MongoOptions.SectionName));
builder.Services.Configure<AiProvidersOptions>(builder.Configuration.GetSection(AiProvidersOptions.SectionName));
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection(SmtpOptions.SectionName));
builder.Services.Configure<OnboardingOptions>(builder.Configuration.GetSection(OnboardingOptions.SectionName));

builder.Services.AddSingleton<MongoContext>();
builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddSingleton<TenantPrefixService>();
builder.Services.AddSingleton<ArtifactNamingService>();
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
builder.Services.AddHostedService<MongoIndexInitializer>();
builder.Services.AddHttpClient<IAiChatClient, AiChatClient>();

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey) || jwtOptions.SigningKey.Contains("SET_IN_SECRET", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException("JWT signing key is not configured. Set Jwt:SigningKey in user-secrets or environment variables.");
}

var mongoOptions = builder.Configuration.GetSection(MongoOptions.SectionName).Get<MongoOptions>() ?? new MongoOptions();
if (string.IsNullOrWhiteSpace(mongoOptions.ConnectionString) || mongoOptions.ConnectionString.Contains("SET_IN_SECRET", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException("Mongo connection string is not configured. Set Mongo:ConnectionString in user-secrets or environment variables.");
}

var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseMiddleware<PreviewTenantMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();

