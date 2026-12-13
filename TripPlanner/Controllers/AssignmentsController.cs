using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers;

[Authorize]
public class AssignmentsController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AssignmentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        db = context;
        _userManager = userManager;
    }

    // activitățile atribuite utilizatorului curent
    public async Task<IActionResult> Mine()
    {
        var userId = _userManager.GetUserId(User);

        ViewBag.Activities = await db.TripActivities
            .Include(a => a.Trip)
            .Where(a => a.AssignedUserId == userId)
            .OrderBy(a => a.Status)
            .ThenBy(a => a.EndDate)
            .ToListAsync();

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Assign(int id, string? userId)
    {
        TripActivity? activity = await db.TripActivities
            .Include(a => a.Trip).ThenInclude(t => t!.Participants)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null || activity.Trip is null)
        {
            return NotFound();
        }

        if (!CanManage(activity.Trip))
        {
            TempData["message"] = "Doar organizatorul poate atribui activități";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index", "Trips");
        }

        if (string.IsNullOrEmpty(userId))
        {
            activity.AssignedUserId = null;
            TempData["message"] = "Activitatea nu mai are un responsabil";
        }
        else if (userId == activity.Trip.OrganizerId || activity.Trip.Participants.Any(p => p.UserId == userId))
        {
            activity.AssignedUserId = userId;
            TempData["message"] = "Activitatea a fost atribuită";
        }
        else
        {
            TempData["message"] = "Activitatea poate fi atribuită doar cuiva din călătorie";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        await db.SaveChangesAsync();

        TempData["messageType"] = "alert-success";
        return RedirectToAction("Show", "Trips", new { id = activity.TripId });
    }

    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int id, ActivityStatus status, string? returnTo)
    {
        TripActivity? activity = await db.TripActivities
            .Include(a => a.Trip)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null || activity.Trip is null)
        {
            return NotFound();
        }

        // organizatorul și adminul pot schimba orice status,
        // un membru doar statusul activităților atribuite lui
        bool isAssigned = activity.AssignedUserId == _userManager.GetUserId(User);

        if (!CanManage(activity.Trip) && !isAssigned)
        {
            TempData["message"] = "Puteți schimba doar statusul activităților atribuite vouă";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index", "Trips");
        }

        if (!Enum.IsDefined(status))
        {
            return BadRequest();
        }

        activity.Status = status;
        await db.SaveChangesAsync();

        TempData["message"] = "Statusul a fost actualizat";
        TempData["messageType"] = "alert-success";

        if (returnTo == "mine")
        {
            return RedirectToAction("Mine");
        }

        return RedirectToAction("Show", "Trips", new { id = activity.TripId });
    }

    private bool CanManage(Trip trip)
    {
        return trip.OrganizerId == _userManager.GetUserId(User) || User.IsInRole("Admin");
    }
}
