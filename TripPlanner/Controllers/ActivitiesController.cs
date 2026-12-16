using System.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers;

[Authorize]
public class ActivitiesController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;
    private readonly string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };

    public ActivitiesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
    {
        db = context;
        _userManager = userManager;
        _env = env;
    }

    public async Task<IActionResult> Show(int id)
    {
        TripActivity? activity = await db.TripActivities
            .Include(a => a.Trip).ThenInclude(t => t!.Participants)
            .Include(a => a.AssignedUser)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null || activity.Trip is null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        bool isParticipant = activity.Trip.Participants.Any(p => p.UserId == userId);

        if (!CanManage(activity.Trip) && !isParticipant)
        {
            TempData["message"] = "Nu aveți acces la această activitate";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index", "Trips");
        }

        ViewBag.CanManage = CanManage(activity.Trip);
        ViewBag.EmbedUrl = activity.VideoUrl is null ? null : GetEmbedUrl(activity.VideoUrl);

        return View(activity);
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
    public async Task<IActionResult> New(TripActivity activity, IFormFile? Image)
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
        activity.MediaPath = null;

        CheckImage(Image);
        CheckVideo(activity.VideoUrl);
        CheckTripDates(activity, trip);

        if (Image is null && string.IsNullOrEmpty(activity.VideoUrl))
        {
            ModelState.AddModelError("MediaPath", "Adăugați o imagine sau un link video");
        }

        if (ModelState.IsValid)
        {
            if (Image != null)
            {
                activity.MediaPath = await SaveImage(Image);
            }

            db.TripActivities.Add(activity);
            await db.SaveChangesAsync();

            TempData["message"] = "Activitatea a fost adăugată";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        return View(activity);
    }

    public async Task<IActionResult> Edit(int id)
    {
        TripActivity? activity = await db.TripActivities
            .Include(a => a.Trip)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null || activity.Trip is null)
        {
            return NotFound();
        }

        if (!CanManage(activity.Trip))
        {
            TempData["message"] = "Doar organizatorul poate modifica această activitate";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index", "Trips");
        }

        return View(activity);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, TripActivity requestActivity, IFormFile? Image)
    {
        TripActivity? activity = await db.TripActivities
            .Include(a => a.Trip)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null || activity.Trip is null)
        {
            return NotFound();
        }

        if (!CanManage(activity.Trip))
        {
            TempData["message"] = "Doar organizatorul poate modifica această activitate";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index", "Trips");
        }

        CheckImage(Image);
        CheckVideo(requestActivity.VideoUrl);
        CheckTripDates(requestActivity, activity.Trip);

        if (Image is null && activity.MediaPath is null && string.IsNullOrEmpty(requestActivity.VideoUrl))
        {
            ModelState.AddModelError("MediaPath", "Adăugați o imagine sau un link video");
        }

        if (ModelState.IsValid)
        {
            activity.Title = requestActivity.Title;
            activity.Description = requestActivity.Description;
            activity.StartDate = requestActivity.StartDate;
            activity.EndDate = requestActivity.EndDate;
            activity.VideoUrl = requestActivity.VideoUrl;

            if (Image != null)
            {
                DeleteImage(activity.MediaPath);
                activity.MediaPath = await SaveImage(Image);
            }

            await db.SaveChangesAsync();

            TempData["message"] = "Activitatea a fost modificată";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", new { id });
        }

        requestActivity.MediaPath = activity.MediaPath;
        return View(requestActivity);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        TripActivity? activity = await db.TripActivities
            .Include(a => a.Trip)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null || activity.Trip is null)
        {
            return NotFound();
        }

        if (!CanManage(activity.Trip))
        {
            TempData["message"] = "Doar organizatorul poate șterge această activitate";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index", "Trips");
        }

        db.TripActivities.Remove(activity);
        await db.SaveChangesAsync();
        DeleteImage(activity.MediaPath);

        TempData["message"] = "Activitatea a fost ștearsă";
        TempData["messageType"] = "alert-success";
        return RedirectToAction("Show", "Trips", new { id = activity.TripId });
    }

    private bool CanManage(Trip trip)
    {
        return trip.OrganizerId == _userManager.GetUserId(User) || User.IsInRole("Admin");
    }

    private void CheckTripDates(TripActivity activity, Trip trip)
    {
        if (activity.StartDate?.Date < trip.CreatedAt.Date)
        {
            ModelState.AddModelError("StartDate", $"Activitatea nu poate începe înainte de crearea călătoriei ({trip.CreatedAt:dd.MM.yyyy})");
        }

        if (activity.EndDate?.Date > trip.EndDate?.Date)
        {
            ModelState.AddModelError("EndDate", $"Activitatea trebuie să se termine până la finalul călătoriei ({trip.EndDate:dd.MM.yyyy})");
        }
    }

    private void CheckImage(IFormFile? image)
    {
        if (image is null)
        {
            return;
        }

        string extension = Path.GetExtension(image.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            ModelState.AddModelError("MediaPath", "Sunt permise doar imagini jpg, jpeg, png sau gif");
        }
        else if (image.Length > 5 * 1024 * 1024)
        {
            ModelState.AddModelError("MediaPath", "Imaginea poate avea cel mult 5 MB");
        }
    }

    private void CheckVideo(string? videoUrl)
    {
        if (!string.IsNullOrEmpty(videoUrl) && GetEmbedUrl(videoUrl) is null)
        {
            ModelState.AddModelError("VideoUrl", "Linkul trebuie să fie un video de pe YouTube sau Vimeo");
        }
    }

    private static string? GetEmbedUrl(string videoUrl)
    {
        if (!Uri.TryCreate(videoUrl, UriKind.Absolute, out Uri? uri))
        {
            return null;
        }

        string host = uri.Host.Replace("www.", "");
        string path = uri.AbsolutePath.Trim('/');

        if (host == "youtube.com" && path == "watch")
        {
            string? videoId = HttpUtility.ParseQueryString(uri.Query)["v"];
            return string.IsNullOrEmpty(videoId) ? null : "https://www.youtube.com/embed/" + videoId;
        }

        if (host == "youtu.be" && path != "")
        {
            return "https://www.youtube.com/embed/" + path;
        }

        if (host == "vimeo.com" && path != "" && path.All(char.IsDigit))
        {
            return "https://player.vimeo.com/video/" + path;
        }

        return null;
    }

    private async Task<string> SaveImage(IFormFile image)
    {
        string folder = Path.Combine(_env.WebRootPath, "uploads", "activities");
        Directory.CreateDirectory(folder);

        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName).ToLowerInvariant();

        using (var fileStream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
        {
            await image.CopyToAsync(fileStream);
        }

        return "/uploads/activities/" + fileName;
    }

    private void DeleteImage(string? mediaPath)
    {
        if (mediaPath is null)
        {
            return;
        }

        string fullPath = Path.Combine(_env.WebRootPath, mediaPath.TrimStart('/'));

        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }
}
