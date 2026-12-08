using Asp.Versioning;
using PharmacyMS.Application.Features.Authentication.RateLimitPolicies;
using PharmacyMS.Domain.Common.Results;
using Serilog;
using System.Threading.RateLimiting;

namespace PharmacyMS.Api.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSerilog((serviceProvider, logger) => logger
                .ReadFrom.Configuration(configuration)
                .ReadFrom.Services(serviceProvider));

            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
                .AddMvc()
                .AddApiExplorer(options =>
                {
                    options.GroupNameFormat = "'v'VVV";
                    options.SubstituteApiVersionInUrl = true;
                });

            services.AddOpenApi("v1");

            services.AddSignalR();

            services.AddCors(options => options.AddDefaultPolicy(policy => policy
                .WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()));

            services.AddRateLimitingDependencies();

            return services;
        }

        public static IServiceCollection AddRateLimitingDependencies(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.AddPolicy(RateLimitPolicies.Login, httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 5,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        }));

                options.OnRejected = async (context, cancellationToken) =>
                {
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                        context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

                    var result = new ServiceOperationResult();
                    result.AddError(Error.TooManyRequests("RateLimit.Exceeded", "Too many requests. Try again later."));

                    await context.HttpContext.Response.WriteAsJsonAsync(result, cancellationToken);
                };
            });

            return services;
        }
    }
}