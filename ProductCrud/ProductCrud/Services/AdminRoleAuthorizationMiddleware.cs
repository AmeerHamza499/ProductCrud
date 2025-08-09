using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ProductCrud.Services
{
    public class AdminRoleAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;

        public AdminRoleAuthorizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var isAdmin = context.User.Claims.Any(c => c.Type == "role" && c.Value == "Admin");
                if (!isAdmin)
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsync("Forbidden: Admin role required.");
                        return;
                    }
                    else
                    {
                        context.Response.Redirect("/Account/Login");
                        return;
                    }
                }
            }
            await _next(context);
        }
    }
} 