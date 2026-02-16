using CodeName.Web.Filters;
using CodeName.Web.Services;
using CodeName.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CodeName.Web.Controllers;

[SessionAuthorize]
public sealed class DashboardController(ApiGateway apiGateway) : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult Security() => View();

    [HttpGet]
    public IActionResult Subscription() => View();

    [HttpGet]
    public IActionResult Chat() => View(new ChatViewModel());

    [HttpPost]
    public async Task<IActionResult> Chat(ChatViewModel model)
    {
        var token = HttpContext.Session.GetString("access_token") ?? string.Empty;
        model.Response = await apiGateway.SendChatAsync(token, model) ?? "Chat request failed.";
        return View(model);
    }
}
