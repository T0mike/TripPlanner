using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers;

[Authorize]
public class ActivitiesController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ActivitiesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        db = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> New(int tripId)
    {
        Trip? trip = await db.Trips.FindAsync(tripId);

        if (trip is null)
        {
            return NotFound();
        }

        if (!CanManage(trip))
        {
            TempData["message"] = "Doar organizatorul poate adăuga activități";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index", "Trips");
        }

        TripActivity activity = new TripActivity { TripId = tripId };

        return View(activity);
    }

    [HttpPost]
    public async Task<IActionResult> New(TripActivity activity)
    {
        Trip? trip = await db.Trips.FindAsync(activity.TripId);

        if (trip is null)
        {
            return NotFound();
        }

        if (!CanManage(trip))
        {
            TempData["message"] = "Doar organizatorul poate adăuga activități";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index", "Trips");
        }

        activity.Status = ActivityStatus.DeFacut;
        activity.AssignedUserId = null;

        if (ModelState.IsValid)
        {
            db.TripActivities.Add(activity);
            await db.SaveChangesAsync();

            TempData["message"] = "Activitatea a fost adăugată";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        return View(activity);
    }

    private bool CanManage(Trip trip)
    {
        return trip.OrganizerId == _userManager.GetUserId(User) || User.IsInRole("Admin");
    }
}
