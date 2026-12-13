using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        ViewBag.CanManage = CanManage(trip);
        ViewBag.UserId = userId;

        if (CanManage(trip))
        {
            ViewBag.Users = await GetAvailableUsers(trip);
        }

        return View(trip);
    }

    public IActionResult New()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> New(Trip trip)
    {
        // cine creează călătoria devine organizatorul ei
        trip.OrganizerId = _userManager.GetUserId(User);
        trip.CreatedAt = DateTime.Now;

        if (ModelState.IsValid)
        {
            db.Trips.Add(trip);
            await db.SaveChangesAsync();

            TempData["message"] = "Călătoria a fost creată";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", new { id = trip.Id });
        }

        return View(trip);
    }

    public async Task<IActionResult> Edit(int id)
    {
        Trip? trip = await db.Trips.FindAsync(id);

        if (trip is null)
        {
            return NotFound();
        }

        if (!CanManage(trip))
        {
            TempData["message"] = "Doar organizatorul poate modifica această călătorie";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }

        return View(trip);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Trip requestTrip)
    {
        Trip? trip = await db.Trips.FindAsync(id);

        if (trip is null)
        {
            return NotFound();
        }

        if (!CanManage(trip))
        {
            TempData["message"] = "Doar organizatorul poate modifica această călătorie";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }

        if (ModelState.IsValid)
        {
            trip.Title = requestTrip.Title;
            trip.Destination = requestTrip.Destination;
            trip.Description = requestTrip.Description;
            trip.StartDate = requestTrip.StartDate;
            trip.EndDate = requestTrip.EndDate;
            await db.SaveChangesAsync();

            TempData["message"] = "Călătoria a fost modificată";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", new { id });
        }

        return View(requestTrip);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        Trip? trip = await db.Trips.FindAsync(id);

        if (trip is null)
        {
            return NotFound();
        }

        if (!CanManage(trip))
        {
            TempData["message"] = "Doar organizatorul poate șterge această călătorie";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }

        // participările și activitățile se șterg în cascadă
        db.Trips.Remove(trip);
        await db.SaveChangesAsync();

        TempData["message"] = "Călătoria a fost ștearsă";
        TempData["messageType"] = "alert-success";
        return RedirectToAction("Index");
    }

    // organizatorul călătoriei sau administratorul
    private bool CanManage(Trip trip)
    {
        return trip.OrganizerId == _userManager.GetUserId(User) || User.IsInRole("Admin");
    }

    // utilizatorii care pot fi adăugați: nu sunt organizatorul și nu participă deja
    private async Task<IEnumerable<SelectListItem>> GetAvailableUsers(Trip trip)
    {
        var participantIds = trip.Participants.Select(p => p.UserId).ToList();

        var users = await db.Users
            .Where(u => u.Id != trip.OrganizerId && !participantIds.Contains(u.Id))
            .OrderBy(u => u.UserName)
            .ToListAsync();

        return users.Select(u => new SelectListItem { Value = u.Id, Text = u.UserName });
    }
}
