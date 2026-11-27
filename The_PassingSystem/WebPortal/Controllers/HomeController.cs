using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheTrafficWebPortal.Data;
using TheTrafficWebPortal.Models;

namespace TheTrafficWebPortal.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.Identity!.Name;

        // Get statistics based on user role
        ViewBag.IsAdmin = User.IsInRole("admin");

        if (User.IsInRole("admin") || User.IsInRole("موظف"))
        {
            ViewBag.VehicleCount = await _context.Vehicles.CountAsync(v => v.VehicleStop == 0);
            ViewBag.ViolationCount = await _context.VehicleViolations.CountAsync();
            ViewBag.AccidentCount = await _context.Accidents.CountAsync();
            ViewBag.ComplaintCount = await _context.Complaints.CountAsync();
            ViewBag.UserCount = await _context.Users.CountAsync();
        }
        else
        {
            // For regular users, show only their own data
            var userVehicles = await _context.Vehicles.Where(v => v.UserId == userId).ToListAsync();
            ViewBag.VehicleCount = userVehicles.Count;
            ViewBag.ViolationCount = await _context.VehicleViolations
                .Where(vv => userVehicles.Select(v => v.VehicleId).Contains(vv.VehicleId!.Value))
                .CountAsync();
            ViewBag.AccidentCount = 0;
            ViewBag.ComplaintCount = 0;
            ViewBag.UserCount = 0;
        }

        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}