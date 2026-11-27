using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheTrafficWebPortal.Data;
using TheTrafficWebPortal.Models;

namespace TheTrafficWebPortal.Controllers;

[Authorize]
public class ViolationController : Controller
{
    private readonly ApplicationDbContext _context;

    public ViolationController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.Identity!.Name;
        List<VehicleViolation> violations;

        if (User.IsInRole("admin") || User.IsInRole("موظف") || User.IsInRole("شرطي"))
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

    public async Task<IActionResult> Details(long id)
    {
        var violation = await _context.VehicleViolations
            .Include(v => v.Violation)
            .Include(v => v.Vehicle)
            .Include(v => v.Province)
            .FirstOrDefaultAsync(v => v.VehicleViolationId == id);

        if (violation == null)
        {
            return NotFound();
        }

        // Check permission
        var userId = User.Identity!.Name;
        if (!User.IsInRole("admin") && !User.IsInRole("موظف") && !User.IsInRole("شرطي"))
        {
            var userVehicles = await _context.Vehicles.Where(v => v.UserId == userId).ToListAsync();
            var vehicleIds = userVehicles.Select(v => v.VehicleId).ToList();
            if (!vehicleIds.Contains(violation.VehicleId!.Value))
            {
                return Forbid();
            }
        }

        return View(violation);
    }

    [Authorize(Roles = "admin,موظف,شرطي")]
    public IActionResult Create()
    {
        ViewBag.Vehicles = _context.Vehicles.Where(v => v.VehicleStop == 0).ToList();
        ViewBag.Violations = _context.Violations.ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "admin,موظف,شرطي")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VehicleViolation model)
    {
        if (ModelState.IsValid)
        {
            model.ViolationStop = 0;
            model.DeviceId = 1; // Default device
            _context.Add(model);
            await _context.SaveChangesAsync();

            // Log the action
            await LogAction("Create", model.VehicleViolationId, "VehicleViolation");

            return RedirectToAction(nameof(Index));
        }
        ViewBag.Vehicles = _context.Vehicles.Where(v => v.VehicleStop == 0).ToList();
        ViewBag.Violations = _context.Violations.ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View(model);
    }

    [Authorize(Roles = "admin,موظف")]
    public async Task<IActionResult> Edit(long id)
    {
        var violation = await _context.VehicleViolations.FindAsync(id);
        if (violation == null)
        {
            return NotFound();
        }
        ViewBag.Vehicles = _context.Vehicles.Where(v => v.VehicleStop == 0).ToList();
        ViewBag.Violations = _context.Violations.ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View(violation);
    }

    [HttpPost]
    [Authorize(Roles = "admin,موظف")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, VehicleViolation model)
    {
        if (id != model.VehicleViolationId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(model);
                await _context.SaveChangesAsync();

                // Log the action
                await LogAction("Edit", model.VehicleViolationId, "VehicleViolation");

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ViolationExists(model.VehicleViolationId))
                {
                    return NotFound();
                }
                throw;
            }
        }
        ViewBag.Vehicles = _context.Vehicles.Where(v => v.VehicleStop == 0).ToList();
        ViewBag.Violations = _context.Violations.ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View(model);
    }

    [Authorize(Roles = "admin,موظف")]
    public async Task<IActionResult> Delete(long id)
    {
        var violation = await _context.VehicleViolations
            .Include(v => v.Violation)
            .Include(v => v.Vehicle)
            .FirstOrDefaultAsync(v => v.VehicleViolationId == id);

        if (violation == null)
        {
            return NotFound();
        }

        return View(violation);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "admin,موظف")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var violation = await _context.VehicleViolations.FindAsync(id);
        if (violation != null)
        {
            violation.ViolationStop = 1; // Soft delete
            _context.Update(violation);
            await _context.SaveChangesAsync();

            // Log the action
            await LogAction("Delete", id, "VehicleViolation");
        }
        return RedirectToAction(nameof(Index));
    }

    private bool ViolationExists(long id)
    {
        return _context.VehicleViolations.Any(e => e.VehicleViolationId == id);
    }

    private async Task LogAction(string action, long recordId, string tableName)
    {
        var log = new Log
        {
            DeviceId = 1,
            CreatedRecord = action == "Create" ? recordId : null,
            DeletedRecord = action == "Delete" ? recordId : null,
            UpdatedRecord = action == "Edit" ? recordId : null,
            ProvinceId = 1,
            TableName = tableName,
            LogDateTime = DateTime.Now
        };
        _context.Logs.Add(log);
        await _context.SaveChangesAsync();
    }
}