using System.Globalization;
using Triad.Io.Web.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddControllersWithViews().AddViewLocalization().AddDataAnnotationsLocalization();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".TriadIo.Web.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

var dataProtectionKeysPath = Path.Combine(builder.Environment.ContentRootPath, "runtime", "dataprotection-keys");
Directory.CreateDirectory(dataProtectionKeysPath);
builder.Services
    .AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath))
    .SetApplicationName("Triad.Io.Web");

builder.Services.AddHttpClient("ApiClient", client =>
{
    var configuredBaseUrl = builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5100/";
    var baseUrl = ResolveApiBaseUrl(configuredBaseUrl);
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services.AddSingleton<ApiGateway>();

var app = builder.Build();

var supportedCultures = new[]
{
    new CultureInfo("en"),
    new CultureInfo("pt-BR"),
    new CultureInfo("es")
};

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

static string ResolveApiBaseUrl(string configuredBaseUrl)
{
    if (!Uri.TryCreate(configuredBaseUrl, UriKind.Absolute, out var uri))
    {
        return "http://localhost:5282/";
    }

    var runningInContainer = string.Equals(
        Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER"),
        "true",
        StringComparison.OrdinalIgnoreCase);

    // "api:8080" only resolves in Docker network. For local runs, fallback to local API port.
    if (!runningInContainer && string.Equals(uri.Host, "api", StringComparison.OrdinalIgnoreCase))
    {
        return "http://localhost:5282/";
    }

    return configuredBaseUrl;
}
