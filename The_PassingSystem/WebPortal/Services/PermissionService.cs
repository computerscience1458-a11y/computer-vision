using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TheTrafficWebPortal.Data;

namespace TheTrafficWebPortal.Services;

public interface IPermissionService
{
    Task<bool> HasPermissionAsync(ClaimsPrincipal user, string actionName);
    Task<List<string>> GetUserPermissionsAsync(ClaimsPrincipal user);
}

public class PermissionService : IPermissionService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PermissionService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<bool> HasPermissionAsync(ClaimsPrincipal user, string actionName)
    {
        if (user == null || !user.Identity!.IsAuthenticated)
            return false;

        // Admin always has all permissions
        if (await _userManager.IsInRoleAsync(
            await _userManager.FindByIdAsync(_userManager.GetUserId(user)!)!, "admin"))
            return true;

        var userId = _userManager.GetUserId(user);
        if (string.IsNullOrEmpty(userId))
            return false;

        // Check if user has permission through RolesActions
        var hasPermission = await _context.RolesActions
            .Include(ra => ra.Role)
            .Where(ra => ra.Role!.Id == userId || 
                        _context.UserRoles.Any(ur => ur.UserId == userId && ur.RoleId == ra.RoleId))
            .AnyAsync(ra => ra.Action!.ActionName == actionName);

        return hasPermission;
    }

    public async Task<List<string>> GetUserPermissionsAsync(ClaimsPrincipal user)
    {
        if (user == null || !user.Identity!.IsAuthenticated)
            return new List<string>();

        var userId = _userManager.GetUserId(user);
        if (string.IsNullOrEmpty(userId))
            return new List<string>();

        // Admin gets all actions
        if (await _userManager.IsInRoleAsync(
            await _userManager.FindByIdAsync(userId)!, "admin"))
        {
            return await _context.Actions.Select(a => a.ActionName!).ToListAsync();
        }

        // Regular user gets permissions through their roles
        var permissions = await _context.RolesActions
            .Include(ra => ra.Action)
            .Where(ra => _context.UserRoles.Any(ur => ur.UserId == userId && ur.RoleId == ra.RoleId))
            .Select(ra => ra.Action!.ActionName!)
            .ToListAsync();

        return permissions;
    }
}