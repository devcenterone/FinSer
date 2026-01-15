using Microsoft.AspNetCore.Authorization;

public class PermissionRequirement : IAuthorizationRequirement
{
    public string[] Permissions { get; set; }
    
    public PermissionRequirement(params string[] permissions)
    {
        Permissions = permissions;
    }
}