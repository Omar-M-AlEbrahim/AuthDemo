using Microsoft.AspNetCore.Authorization;

namespace AuthDemo.Requirements
{
    // يمثل أي Permission كمتطلب للتفويض
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string Permission { get; }
        public PermissionRequirement(string permission) => Permission = permission;
    }
}
