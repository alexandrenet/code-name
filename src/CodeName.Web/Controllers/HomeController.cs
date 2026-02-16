using CodeName.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CodeName.Web.Controllers;

[SessionAuthorize]
public sealed class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Dashboard");
}
