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

    private bool CanManage(Trip trip)
    {
        return trip.OrganizerId == _userManager.GetUserId(User) || User.IsInRole("Admin");
    }
}
