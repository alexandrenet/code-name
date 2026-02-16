using Triad.Io.Web.Services;
using Triad.Io.Web.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace Triad.Io.Web.Controllers;

public sealed class AccountController(ApiGateway apiGateway, IWebHostEnvironment environment) : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        var model = new LoginViewModel();

        if (environment.IsDevelopment())
        {
            model.Email = "admin@triad-io.local";
            model.Password = "Admin@1234";
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await apiGateway.LoginAsync(model);
        if (!result.Success || string.IsNullOrWhiteSpace(result.Token))
        {
            ViewBag.Error = "Invalid credentials.";
            return View(model);
        }

        HttpContext.Session.SetString("access_token", result.Token);
        HttpContext.Session.SetString("role", result.Role ?? string.Empty);
        HttpContext.Session.SetString("tenant_prefix", result.TenantPrefix ?? string.Empty);

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterTenantViewModel());

    [HttpPost]
    public async Task<IActionResult> Register(RegisterTenantViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var created = await apiGateway.RegisterTenantAsync(model);
        if (!created)
        {
            ViewBag.Error = "Registration failed.";
            return View(model);
        }

        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}

