using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheTrafficWebPortal.Data;
using TheTrafficWebPortal.Models;

namespace TheTrafficWebPortal.Controllers;

[Authorize]
public class AccidentController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccidentController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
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

    public async Task<IActionResult> Details(long id)
    {
        var accident = await _context.Accidents
            .Include(a => a.AccidentType)
            .Include(a => a.Province)
            .FirstOrDefaultAsync(a => a.AccidentId == id);

        if (accident == null)
        {
            return NotFound();
        }

        // Check permission
        if (!User.IsInRole("admin") && !User.IsInRole("موظف") && !User.IsInRole("شرطي"))
        {
            return Forbid();
        }

        // Get damaged vehicles and people
        ViewBag.DamagedVehicles = await _context.DamagedVehicles
            .Include(dv => dv.Vehicle)
            .Where(dv => dv.AccidentId == id)
            .ToListAsync();

        ViewBag.DamagedPeople = await _context.DamagedPeople
            .Where(dp => dp.AccidentId == id)
            .ToListAsync();

        return View(accident);
    }

    [Authorize(Roles = "admin,موظف,شرطي")]
    public IActionResult Create()
    {
        ViewBag.AccidentTypes = _context.AccidentTypes.ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "admin,موظف,شرطي")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Accident model)
    {
        if (ModelState.IsValid)
        {
            model.DeviceId = 1; // Default device
            _context.Add(model);
            await _context.SaveChangesAsync();

            // Log the action
            await LogAction("Create", model.AccidentId, "Accident");

            return RedirectToAction(nameof(Index));
        }
        ViewBag.AccidentTypes = _context.AccidentTypes.ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View(model);
    }

    [Authorize(Roles = "admin,موظف")]
    public async Task<IActionResult> Edit(long id)
    {
        var accident = await _context.Accidents.FindAsync(id);
        if (accident == null)
        {
            return NotFound();
        }
        ViewBag.AccidentTypes = _context.AccidentTypes.ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View(accident);
    }

    [HttpPost]
    [Authorize(Roles = "admin,موظف")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, Accident model)
    {
        if (id != model.AccidentId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(model);
                await _context.SaveChangesAsync();

                await LogAction("Edit", model.AccidentId, "Accident");

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AccidentExists(model.AccidentId))
                {
                    return NotFound();
                }
                throw;
            }
        }
        ViewBag.AccidentTypes = _context.AccidentTypes.ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View(model);
    }

    [Authorize(Roles = "admin,موظف")]
    public async Task<IActionResult> Delete(long id)
    {
        var accident = await _context.Accidents
            .Include(a => a.AccidentType)
            .FirstOrDefaultAsync(a => a.AccidentId == id);

        if (accident == null)
        {
            return NotFound();
        }

        return View(accident);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "admin,موظف")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var accident = await _context.Accidents.FindAsync(id);
        if (accident != null)
        {
            _context.Remove(accident);
            await _context.SaveChangesAsync();

            await LogAction("Delete", id, "Accident");
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "admin,موظف,شرطي")]
    public IActionResult CreateDamagedVehicle(long accidentId)
    {
        ViewBag.AccidentId = accidentId;
        ViewBag.Vehicles = _context.Vehicles.Where(v => v.VehicleStop == 0).ToList();
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "admin,موظف,شرطي")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDamagedVehicle(DamagedVehicle model)
    {
        if (ModelState.IsValid)
        {
            _context.Add(model);
            await _context.SaveChangesAsync();

            await LogAction("Create", model.DamagedVehicleId, "DamagedVehicle");

            return RedirectToAction(nameof(Details), new { id = model.AccidentId });
        }
        ViewBag.Vehicles = _context.Vehicles.Where(v => v.VehicleStop == 0).ToList();
        return View(model);
    }

    [Authorize(Roles = "admin,موظف,شرطي")]
    public IActionResult CreateDamagedPerson(long accidentId)
    {
        ViewBag.AccidentId = accidentId;
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "admin,موظف,شرطي")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDamagedPerson(DamagedPeople model)
    {
        if (ModelState.IsValid)
        {
            _context.Add(model);
            await _context.SaveChangesAsync();

            await LogAction("Create", model.DamagedId, "DamagedPeople");

            return RedirectToAction(nameof(Details), new { id = model.AccidentId });
        }
        return View(model);
    }

    private bool AccidentExists(long id)
    {
        return _context.Accidents.Any(e => e.AccidentId == id);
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