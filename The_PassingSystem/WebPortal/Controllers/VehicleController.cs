using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheTrafficWebPortal.Data;
using TheTrafficWebPortal.Models;

namespace TheTrafficWebPortal.Controllers;

[Authorize]
public class VehicleController : Controller
{
    private readonly ApplicationDbContext _context;

    public VehicleController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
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

    public async Task<IActionResult> Details(long id)
    {
        var vehicle = await _context.Vehicles
            .Include(v => v.VehicleOwner)
            .Include(v => v.DriverLicense)
            .FirstOrDefaultAsync(v => v.VehicleId == id);

        if (vehicle == null)
        {
            return NotFound();
        }

        // Check if user has permission to view this vehicle
        var userId = User.Identity!.Name;
        if (!User.IsInRole("admin") && !User.IsInRole("موظف") && vehicle.UserId != userId)
        {
            return Forbid();
        }

        return View(vehicle);
    }

    [Authorize(Roles = "admin,موظف")]
    public IActionResult Create()
    {
        ViewBag.Provinces = _context.Provinces.ToList();
        ViewBag.Licenses = _context.DriverLicenses1.ToList();
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "admin,موظف")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Vehicle model)
    {
        if (ModelState.IsValid)
        {
            model.VehicleStop = 0;
            _context.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Provinces = _context.Provinces.ToList();
        ViewBag.Licenses = _context.DriverLicenses1.ToList();
        return View(model);
    }

    [Authorize(Roles = "admin,موظف")]
    public async Task<IActionResult> Edit(long id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null)
        {
            return NotFound();
        }
        ViewBag.Provinces = _context.Provinces.ToList();
        ViewBag.Licenses = _context.DriverLicenses1.ToList();
        return View(vehicle);
    }

    [HttpPost]
    [Authorize(Roles = "admin,موظف")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, Vehicle model)
    {
        if (id != model.VehicleId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VehicleExists(model.VehicleId))
                {
                    return NotFound();
                }
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Provinces = _context.Provinces.ToList();
        ViewBag.Licenses = _context.DriverLicenses1.ToList();
        return View(model);
    }

    [Authorize(Roles = "admin,موظف")]
    public async Task<IActionResult> Delete(long id)
    {
        var vehicle = await _context.Vehicles
            .Include(v => v.VehicleOwner)
            .FirstOrDefaultAsync(v => v.VehicleId == id);

        if (vehicle == null)
        {
            return NotFound();
        }

        return View(vehicle);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "admin,موظف")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle != null)
        {
            vehicle.VehicleStop = 1; // Soft delete
            _context.Update(vehicle);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool VehicleExists(long id)
    {
        return _context.Vehicles.Any(e => e.VehicleId == id);
    }
}