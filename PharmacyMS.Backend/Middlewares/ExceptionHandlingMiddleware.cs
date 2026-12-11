namespace PharmacyMS.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                _logger.LogInformation("Middleware executed before request");

                await _next(httpContext);

                _logger.LogInformation("Middleware executed after request");
            }
            catch (Exception e)
            {
                _logger.LogError("{ExceptionType}: {Message}", e.GetType().ToString(), e.Message);

                if (e.InnerException is not null)
                {
                    _logger.LogError("{ExceptionType}: {Message}", e.InnerException.GetType().ToString(), e.InnerException.Message);
                }

                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

                await httpContext.Response.WriteAsJsonAsync(new { Message = e.Message, Type = e.GetType().ToString() });

            }
        }
    }

    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
