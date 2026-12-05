using Asp.Versioning;
using Serilog;

namespace PharmacyMS.Infrastructure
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

            services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Scoped);

            services.AddCors(options => options.AddDefaultPolicy(policy => policy
                .WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()));

            return services;
        }
    }
}