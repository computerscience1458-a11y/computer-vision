using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheTrafficWebPortal.Data;
using TheTrafficWebPortal.Models;

namespace TheTrafficWebPortal.Controllers;

[Authorize]
public class ComplaintController : Controller
{
    private readonly ApplicationDbContext _context;

    public ComplaintController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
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

    public async Task<IActionResult> Details(long id)
    {
        var complaint = await _context.Complaints
            .Include(c => c.ComplaintType)
            .Include(c => c.Vehicle)
            .Include(c => c.Province)
            .FirstOrDefaultAsync(c => c.ComplaintId == id);

        if (complaint == null)
        {
            return NotFound();
        }

        // Check permission
        if (!User.IsInRole("admin") && !User.IsInRole("موظف"))
        {
            return Forbid();
        }

        return View(complaint);
    }

    [Authorize(Roles = "admin,موظف")]
    public IActionResult Create()
    {
        ViewBag.ComplaintTypes = _context.ComplaintTypes.ToList();
        ViewBag.Vehicles = _context.Vehicles.Where(v => v.VehicleStop == 0).ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "admin,موظف")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Complaint model)
    {
        if (ModelState.IsValid)
        {
            _context.Add(model);
            await _context.SaveChangesAsync();

            await LogAction("Create", model.ComplaintId, "Complaint");

            return RedirectToAction(nameof(Index));
        }
        ViewBag.ComplaintTypes = _context.ComplaintTypes.ToList();
        ViewBag.Vehicles = _context.Vehicles.Where(v => v.VehicleStop == 0).ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View(model);
    }

    [Authorize(Roles = "admin,موظف")]
    public async Task<IActionResult> Edit(long id)
    {
        var complaint = await _context.Complaints.FindAsync(id);
        if (complaint == null)
        {
            return NotFound();
        }
        ViewBag.ComplaintTypes = _context.ComplaintTypes.ToList();
        ViewBag.Vehicles = _context.Vehicles.Where(v => v.VehicleStop == 0).ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View(complaint);
    }

    [HttpPost]
    [Authorize(Roles = "admin,موظف")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, Complaint model)
    {
        if (id != model.ComplaintId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(model);
                await _context.SaveChangesAsync();

                await LogAction("Edit", model.ComplaintId, "Complaint");

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ComplaintExists(model.ComplaintId))
                {
                    return NotFound();
                }
                throw;
            }
        }
        ViewBag.ComplaintTypes = _context.ComplaintTypes.ToList();
        ViewBag.Vehicles = _context.Vehicles.Where(v => v.VehicleStop == 0).ToList();
        ViewBag.Provinces = _context.Provinces.ToList();
        return View(model);
    }

    [Authorize(Roles = "admin,موظف")]
    public async Task<IActionResult> Delete(long id)
    {
        var complaint = await _context.Complaints
            .Include(c => c.ComplaintType)
            .FirstOrDefaultAsync(c => c.ComplaintId == id);

        if (complaint == null)
        {
            return NotFound();
        }

        return View(complaint);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "admin,موظف")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var complaint = await _context.Complaints.FindAsync(id);
        if (complaint != null)
        {
            _context.Remove(complaint);
            await _context.SaveChangesAsync();

            await LogAction("Delete", id, "Complaint");
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Types()
    {
        var types = await _context.ComplaintTypes.ToListAsync();
        return View(types);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateType(ComplaintType model)
    {
        if (ModelState.IsValid)
        {
            _context.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Types));
        }
        return View("Types", _context.ComplaintTypes.ToList());
    }

    private bool ComplaintExists(long id)
    {
        return _context.Complaints.Any(e => e.ComplaintId == id);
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