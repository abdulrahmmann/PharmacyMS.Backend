using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Domain.Users;
using PharmacyMS.Infrastructure.Authentication;
using PharmacyMS.Infrastructure.Caching.Branch;
using PharmacyMS.Infrastructure.Caching.Medicines;
using PharmacyMS.Infrastructure.Caching.Users;
using PharmacyMS.Infrastructure.Persistence;
using PharmacyMS.Infrastructure.Persistence.Interceptors;
using PharmacyMS.Infrastructure.Persistence.Repositories;
using System.Text;

namespace PharmacyMS.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

            var redisConnectionString = configuration.GetConnectionString("Redis")
                    ?? throw new InvalidOperationException("Connection string 'Redis' was not found.");

            services.AddPersistenceDependencies(connectionString);
            services.AddIdentityDependencies();
            services.AddAuthenticationDependencies(configuration);
            services.AddBackgroundJobsDependencies(connectionString);
            services.AddRepositoriesDependencies();
            services.AddCacheServicesDependencies(redisConnectionString);

            // register token service
            services.AddScoped<ITokenService, TokenService>();

            return services;
        }

        private static IServiceCollection AddPersistenceDependencies(this IServiceCollection services, string connectionString)
        {
            // Add HttpContextAccessor.
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            // Add Interceptors.
            services.AddScoped<SoftDeleteInterceptor>();
            services.AddScoped<AuditableEntityInterceptor>();

            // Add Db Context with SQL Server and Interceptors.
            services.AddDbContext<ApplicationDbContext>((interceptor, options) =>
                options.UseSqlServer(connectionString)
                .AddInterceptors(
                    interceptor.GetRequiredService<SoftDeleteInterceptor>(),
                    interceptor.GetRequiredService<AuditableEntityInterceptor>()));

            return services;
        }

        private static IServiceCollection AddIdentityDependencies(this IServiceCollection services)
        {
            services.AddIdentityCore<User>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
                .AddRoles<IdentityRole<int>>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            return services;
        }

        private static IServiceCollection AddAuthenticationDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSection = configuration.GetSection(JwtOptions.SectionName);

            services.AddOptions<JwtOptions>()
                .Bind(jwtSection)
                .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer), "Jwt:Issuer is required.")
                .Validate(o => !string.IsNullOrWhiteSpace(o.Audience), "Jwt:Audience is required.")
                .Validate(o => !string.IsNullOrWhiteSpace(o.SecretKey) && Encoding.UTF8.GetByteCount(o.SecretKey) >= 32, "Jwt:SecretKey must be at least 32 bytes.")
                .ValidateOnStart();

            var jwt = jwtSection.Get<JwtOptions>() ?? new JwtOptions();

            services.AddAuthentication(options =>
            {
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey ?? string.Empty)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

            services.AddAuthorization();

            return services;
        }

        private static IServiceCollection AddBackgroundJobsDependencies(this IServiceCollection services, string connectionString)
        {
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
                {
                    PrepareSchemaIfNecessary = true,
                    QueuePollInterval = TimeSpan.Zero,
                    UseRecommendedIsolationLevel = true,
                    DisableGlobalLocks = true
                }));

            services.AddHangfireServer();

            return services;
        }

        private static IServiceCollection AddRepositoriesDependencies(this IServiceCollection services)
        {
            services.AddScoped(typeof(ICoreRepository<>), typeof(CoreRepository<>));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        private static IServiceCollection AddCacheServicesDependencies(this IServiceCollection services, string redisConnectionString)
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnectionString;
                options.InstanceName = "PharmacyMS:";
            });

            services.AddScoped<IUserCacheService, UserCacheService>();
            services.AddScoped<IBranchCacheService, BranchCacheService>();
            services.AddScoped<IMedicineCacheService, MedicineCacheService>();

            return services;
        }
    }
}