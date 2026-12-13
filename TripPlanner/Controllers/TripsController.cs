using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers;

[Authorize]
public class TripsController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public TripsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        db = context;
        _userManager = userManager;
    }

    // călătoriile pe care le organizez sau la care particip
    // administratorul le vede pe toate
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        IQueryable<Trip> trips = db.Trips
            .Include(t => t.Organizer)
            .Include(t => t.Participants);

        if (!User.IsInRole("Admin"))
        {
            trips = trips.Where(t => t.OrganizerId == userId || t.Participants.Any(p => p.UserId == userId));
        }

        ViewBag.Trips = await trips.OrderBy(t => t.StartDate).ToListAsync();
        ViewBag.UserId = userId;

        return View();
    }

    public async Task<IActionResult> Show(int id)
    {
        Trip? trip = await db.Trips
            .Include(t => t.Organizer)
            .Include(t => t.Participants).ThenInclude(p => p.User)
            .Include(t => t.Activities).ThenInclude(a => a.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trip is null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        bool isParticipant = trip.Participants.Any(p => p.UserId == userId);

        if (!CanManage(trip) && !isParticipant)
        {
            TempData["message"] = "Nu aveți acces la această călătorie";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }

        return View(trip);
    }

    // organizatorul călătoriei sau administratorul
    private bool CanManage(Trip trip)
    {
        return trip.OrganizerId == _userManager.GetUserId(User) || User.IsInRole("Admin");
    }
}
