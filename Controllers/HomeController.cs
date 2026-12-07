using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Models;
using SkillBridge.Services;

namespace SkillBridge.Controllers;

public class HomeController : Controller
{
    private readonly InternshipService _internshipService;

    public HomeController(InternshipService internshipService)
    {
        _internshipService = internshipService;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _internshipService.GetHomePageDataAsync();
        return View(model);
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
