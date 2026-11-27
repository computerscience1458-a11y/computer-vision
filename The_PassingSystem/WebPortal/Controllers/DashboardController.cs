using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheTrafficWebPortal.Data;
using TheTrafficWebPortal.Models;

namespace TheTrafficWebPortal.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.Identity!.Name;

        ViewBag.IsAdmin = User.IsInRole("admin");
        ViewBag.IsEmployee = User.IsInRole("موظف") || User.IsInRole("موظف");
        ViewBag.IsOfficer = User.IsInRole("شرطي") || User.IsInRole("رجل المرور");

        if (User.IsInRole("admin") || User.IsInRole("موظف"))
        {
            ViewBag.VehicleCount = await _context.Vehicles.CountAsync(v => v.VehicleStop == 0);
            ViewBag.ViolationCount = await _context.VehicleViolations.CountAsync();
            ViewBag.AccidentCount = await _context.Accidents.CountAsync();
            ViewBag.ComplaintCount = await _context.Complaints.CountAsync();
            ViewBag.UserCount = await _context.Users.CountAsync();
            ViewBag.ProvinceCount = await _context.Provinces.CountAsync();
            ViewBag.ActiveViolations = await _context.VehicleViolations.CountAsync(v => v.ViolationStop == 0);
            ViewBag.TotalFines = await _context.VehicleViolations.SumAsync(v => v.Remaining ?? 0);
        }
        else
        {
            // For regular users, show only their own data
            var userVehicles = await _context.Vehicles.Where(v => v.UserId == userId).ToListAsync();
            var vehicleIds = userVehicles.Select(v => v.VehicleId).ToList();

            ViewBag.VehicleCount = userVehicles.Count;
            ViewBag.ViolationCount = await _context.VehicleViolations
                .Where(vv => vehicleIds.Contains(vv.VehicleId!.Value))
                .CountAsync();
            ViewBag.AccidentCount = 0;
            ViewBag.ComplaintCount = 0;
            ViewBag.UserCount = 0;
            ViewBag.ProvinceCount = 0;
            ViewBag.ActiveViolations = 0;
            ViewBag.TotalFines = 0;
        }

        return View();
    }

    public async Task<IActionResult> Violations()
    {
        var userId = User.Identity!.Name;
        List<VehicleViolation> violations;

        if (User.IsInRole("admin") || User.IsInRole("موظف"))
        {
            violations = await _context.VehicleViolations
                .Include(v => v.Violation)
                .Include(v => v.Vehicle)
                .Include(v => v.Province)
                .OrderByDescending(v => v.ViolationDateTime)
                .ToListAsync();
        }
        else
        {
            var userVehicles = await _context.Vehicles.Where(v => v.UserId == userId).ToListAsync();
            var vehicleIds = userVehicles.Select(v => v.VehicleId).ToList();

            violations = await _context.VehicleViolations
                .Include(v => v.Violation)
                .Include(v => v.Vehicle)
                .Include(v => v.Province)
                .Where(v => vehicleIds.Contains(v.VehicleId!.Value))
                .OrderByDescending(v => v.ViolationDateTime)
                .ToListAsync();
        }

        return View(violations);
    }

    public async Task<IActionResult> Vehicles()
    {
        var userId = User.Identity!.Name;
        List<Vehicle> vehicles;

        if (User.IsInRole("admin") || User.IsInRole("موظف"))
        {
            vehicles = await _context.Vehicles
                .Include(v => v.VehicleOwner)
                .Include(v => v.DriverLicense)
                .Where(v => v.VehicleStop == 0)
                .OrderBy(v => v.VehicleName)
                .ToListAsync();
        }
        else
        {
            vehicles = await _context.Vehicles
                .Include(v => v.VehicleOwner)
                .Include(v => v.DriverLicense)
                .Where(v => v.UserId == userId && v.VehicleStop == 0)
                .OrderBy(v => v.VehicleName)
                .ToListAsync();
        }

        return View(vehicles);
    }

    public async Task<IActionResult> Accidents()
    {
        var userId = User.Identity!.Name;
        List<Accident> accidents;

        if (User.IsInRole("admin") || User.IsInRole("موظف") || User.IsInRole("شرطي"))
        {
            accidents = await _context.Accidents
                .Include(a => a.AccidentType)
                .Include(a => a.Province)
                .OrderByDescending(a => a.AccidentDateTime)
                .ToListAsync();
        }
        else
        {
            accidents = new List<Accident>();
        }

        return View(accidents);
    }

    public async Task<IActionResult> Complaints()
    {
        var userId = User.Identity!.Name;
        List<Complaint> complaints;

        if (User.IsInRole("admin") || User.IsInRole("موظف"))
        {
            complaints = await _context.Complaints
                .Include(c => c.ComplaintType)
                .Include(c => c.Vehicle)
                .Include(c => c.Province)
                .OrderByDescending(c => c.ComplaintId)
                .ToListAsync();
        }
        else
        {
            complaints = new List<Complaint>();
        }

        return View(complaints);
    }

    public async Task<IActionResult> Drivers()
    {
        var userId = User.Identity!.Name;
        List<DriverLicenses1> drivers;

        if (User.IsInRole("admin") || User.IsInRole("موظف"))
        {
            drivers = await _context.DriverLicenses1
                .Include(d => d.Gender)
                .Include(d => d.Province)
                .Include(d => d.License)
                .OrderBy(d => d.LicenseOwnerName)
                .ToListAsync();
        }
        else
        {
            drivers = new List<DriverLicenses1>();
        }

        return View(drivers);
    }
}