using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace GlobalLead.API.Middleware
{
    public class MaintenanceMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public MaintenanceMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var maintenanceMode = _configuration.GetValue<bool>("Application:MaintenanceMode");
            
            if (maintenanceMode && !context.Request.Path.StartsWithSegments("/health"))
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                context.Response.ContentType = "application/json";
                
                var response = new
                {
                    success = false,
                    message = _configuration["Application:MaintenanceMessage"] ?? "系统正在维护中，请稍后访问",
                    timestamp = DateTime.UtcNow
                };
                
                await context.Response.WriteAsJsonAsync(response);
                return;
            }
            
            await _next(context);
        }
    }
}