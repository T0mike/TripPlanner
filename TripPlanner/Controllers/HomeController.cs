using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext db;

    public HomeController(ApplicationDbContext context)
    {
        db = context;
    }

    // pagina de prezentare, accesibilă și vizitatorilor neautentificați
    public async Task<IActionResult> Index()
    {
        // câteva călătorii din baza de date, afișate ca exemple
        ViewBag.Trips = await db.Trips
            .Include(t => t.Activities)
            .OrderBy(t => t.StartDate)
            .Take(3)
            .ToListAsync();

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
