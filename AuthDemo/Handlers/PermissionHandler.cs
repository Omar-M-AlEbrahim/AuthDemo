using AuthDemo.Requirements;
using Microsoft.AspNetCore.Authorization;

namespace AuthDemo.Handlers
{
    // يفحص إذا كان المستخدم عنده Claim باسم Permission المطلوب
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            if (context.User.HasClaim("Permission", requirement.Permission))
            {
                context.Succeed(requirement); // منح التفويض
            }

            return Task.CompletedTask;
        }
    }
}
