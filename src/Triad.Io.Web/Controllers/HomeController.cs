using Triad.Io.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Triad.Io.Web.Controllers;

[SessionAuthorize]
public sealed class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Dashboard");
}

