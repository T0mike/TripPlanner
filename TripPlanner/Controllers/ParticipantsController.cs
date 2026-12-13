using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers;

[Authorize]
public class ParticipantsController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ParticipantsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        db = context;
        _userManager = userManager;
    }

    [HttpPost]
    public async Task<IActionResult> Add(int tripId, string? userId)
    {
        Trip? trip = await db.Trips
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == tripId);

        if (trip is null)
        {
            return NotFound();
        }

        if (!CanManage(trip))
        {
            TempData["message"] = "Doar organizatorul poate gestiona participanții";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index", "Trips");
        }

        if (string.IsNullOrEmpty(userId) || await _userManager.FindByIdAsync(userId) is null)
        {
            TempData["message"] = "Selectați un utilizator";
            TempData["messageType"] = "alert-warning";
        }
        else if (userId == trip.OrganizerId || trip.Participants.Any(p => p.UserId == userId))
        {
            TempData["message"] = "Utilizatorul face deja parte din călătorie";
            TempData["messageType"] = "alert-warning";
        }
        else
        {
            db.TripParticipants.Add(new TripParticipant
            {
                TripId = tripId,
                UserId = userId,
                JoinedAt = DateTime.Now
            });
            await db.SaveChangesAsync();

            TempData["message"] = "Participantul a fost adăugat";
            TempData["messageType"] = "alert-success";
        }

        return RedirectToAction("Show", "Trips", new { id = tripId });
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int tripId, string userId)
    {
        Trip? trip = await db.Trips.FindAsync(tripId);

        if (trip is null)
        {
            return NotFound();
        }

        if (!CanManage(trip))
        {
            TempData["message"] = "Doar organizatorul poate gestiona participanții";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index", "Trips");
        }

        TripParticipant? participant = await db.TripParticipants.FindAsync(tripId, userId);

        if (participant is null)
        {
            return NotFound();
        }

        // activitățile atribuite lui în această călătorie rămân fără responsabil
        var assigned = await db.TripActivities
            .Where(a => a.TripId == tripId && a.AssignedUserId == userId)
            .ToListAsync();

        foreach (var activity in assigned)
        {
            activity.AssignedUserId = null;
        }

        db.TripParticipants.Remove(participant);
        await db.SaveChangesAsync();

        TempData["message"] = "Participantul a fost eliminat";
        TempData["messageType"] = "alert-success";
        return RedirectToAction("Show", "Trips", new { id = tripId });
    }

    private bool CanManage(Trip trip)
    {
        return trip.OrganizerId == _userManager.GetUserId(User) || User.IsInRole("Admin");
    }
}
