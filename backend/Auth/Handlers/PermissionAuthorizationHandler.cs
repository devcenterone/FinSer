// Authorization/Handlers/PermissionAuthorizationHandler.cs
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

public class PermissionAuthorizationHandler : 
    AuthorizationHandler<PermissionRequirement>
{
    private readonly IPermissionService _permissionService;
    
    // Add constructor to inject the service
    public PermissionAuthorizationHandler(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }
    
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
            return;
        
        // Fetch current permissions (cached)
        var permissions = await _permissionService
            .GetPermissionsForUserAsync(userId);
        
        if (requirement.Permissions.Any(p => permissions.Contains(p)))
            context.Succeed(requirement);
    }
}
