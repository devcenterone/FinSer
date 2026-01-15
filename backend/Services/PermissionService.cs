// Infrastructure/Authorization/Services/PermissionService.cs
using Microsoft.Extensions.Caching.Memory;
public interface IPermissionService
{
    Task<IEnumerable<string>> GetPermissionsForUserAsync(string userId);
    Task<bool> HasPermissionAsync(string userId, string permission);
}

public class PermissionService : IPermissionService
{
    private readonly IMemoryCache _cache;
    
    // Hardcoded user-role mapping
    private static readonly Dictionary<string, List<string>> UserRoles = new()
    {
        { "1", new List<string> { "Admin" } },
        { "2", new List<string> { "Manager" } },
        { "3", new List<string> { "User" } },
        { "4", new List<string> { "Manager", "User" } }
    };
    
    // Hardcoded role-permission mapping
    private static readonly Dictionary<string, List<string>> RolePermissions = new()
    {
        { "Admin", new List<string> 
            { 
                "Admin.View", 
                "Admin.Create", 
                "Admin.Edit", 
                "Admin.Delete",
                "User.View",
                "User.Create",
                "User.Edit",
                "User.Delete",
                "Products.View",
                "Products.Create",
                "Products.Edit",
                "Products.Delete"
            } 
        },
        { "Manager", new List<string> 
            { 
                "User.View", 
                "User.Create",
                "Products.View",
                "Products.Create",
                "Products.Edit"
            } 
        },
        { "User", new List<string> 
            { 
                "Products.View",
                "User.View"
            } 
        }
    };
    
    // Optional: Hardcoded user-specific permission overrides
    private static readonly Dictionary<string, List<string>> UserSpecificPermissions = new()
    {
        { "1", new List<string> { "Products.Create" } }, 
        { "1", new List<string> { "Products.Edit" } } 
    };
    
    public PermissionService(IMemoryCache cache)
    {
        _cache = cache;
    }
    
   public Task<IEnumerable<string>> GetPermissionsForUserAsync(string userId)
{
    var cacheKey = $"user_permissions_{userId}";
    
    var permissions = _cache.GetOrCreate(cacheKey, entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        
        // Check if user exists
        if (!UserRoles.ContainsKey(userId))
            return new List<string>();
        
        var userRoles = UserRoles[userId];
        
        // Get permissions from all user's roles
        var rolePermissions = userRoles
            .Where(role => RolePermissions.ContainsKey(role))
            .SelectMany(role => RolePermissions[role])
            .Distinct()
            .ToList();
        
        // Get user-specific permission overrides
        var userPermissions = UserSpecificPermissions.ContainsKey(userId)
            ? UserSpecificPermissions[userId]
            : new List<string>();
        
        // Combine permissions
        return rolePermissions.Union(userPermissions).ToList();
    });
    
    return Task.FromResult<IEnumerable<string>>(permissions ?? new List<string>());
}

    public async Task<bool> HasPermissionAsync(string userId, string permission)
    {
        var permissions = await GetPermissionsForUserAsync(userId);
        return permissions.Contains(permission);
    }
}
