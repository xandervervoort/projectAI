using System.Diagnostics;
using IP.BL.AI.Services;
using IP.BL.Domain.Tenant;
using Microsoft.AspNetCore.Mvc;
using IP.UI.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace IP.UI.MVC.Controllers;

public class HomeController : Controller
{
    private readonly TenantContext _tenantContext;
    private readonly PromptLoader _promptLoader;

    public HomeController(TenantContext tenantContext, PromptLoader promptLoader)
    {
        _tenantContext = tenantContext;
        _promptLoader = promptLoader;
    }

    public IActionResult Index()
    {
        if (_tenantContext.Tenant == null)
            return View();

        if (_tenantContext.Tenant.IsAdmin)
            return View();

        return RedirectToAction("Index", "Platform");
    }

    [Authorize]
    [HttpGet]
    public IActionResult GlobalPromptSettings()
    {
        if (!User.IsInRole(Constans.TheClubRole))
        {
            return Unauthorized();
        }
        if (_tenantContext.Tenant?.IsAdmin != true)
            return Forbid();

        return View(_promptLoader.GetAll());
    }

    [Authorize]
    [HttpPost]
    public IActionResult GlobalPromptSettings(string service, string promptName, string content)
    {
        if (!User.IsInRole(Constans.TheClubRole))
        {
            return Unauthorized();
        }

        if (_tenantContext.Tenant?.IsAdmin != true)
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(service) || string.IsNullOrWhiteSpace(promptName))
            return BadRequest("Service and prompt name are required.");

        _promptLoader.Save(service, promptName, content ?? string.Empty);

        TempData["SuccessMessage"] = $"Prompt '{promptName}' for service '{service}' has been saved successfully.";
        return RedirectToAction(nameof(GlobalPromptSettings));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}