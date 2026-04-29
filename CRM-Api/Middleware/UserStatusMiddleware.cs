using CRM_Api.Models;
using CRM_Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CRM_Api.Middleware
{
    public class UserStatusMiddleware
    {
        private readonly RequestDelegate _next;

        public UserStatusMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, UserManager<User> userManager, IUserContext userContext)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userId = userContext.UserId;
                if (userId.HasValue)
                {
                    var user = await userManager.FindByIdAsync(userId.Value.ToString());
                    
                    if (user != null && user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow)
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsJsonAsync(new { message = "Access Denied: Your account has been deactivated. Please contact your system administrator for assistance." });
                        return;
                    }
                }
            }

            await _next(context);
        }
    }
}
