using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using asp_project.Models;
using asp_project.Data;

namespace asp_project.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly ApplicationDbContext _context;

    public HomeController(
        ILogger<HomeController> logger,
        ApplicationDbContext context)
    {
        _logger = logger;

        _context = context;
    }

    public IActionResult Index()
    {
        var categories = _context.Categories.ToList();

        return View(categories);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Login()
    {
        return View();
    }

    public IActionResult Register()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
    }
    public IActionResult Category(int id)
    {
        var events = _context.Events
            .Where(e => e.CategoryId == id)
            .ToList();

        return View(events);
    }
}