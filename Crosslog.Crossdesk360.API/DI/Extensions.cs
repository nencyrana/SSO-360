using Crosslog.Crossdesk360.API.Services;
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.DI;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.DI;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Infrastructure.DI;
using Crosslog.Crossdesk360.Resources;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Refit;
using System.Net.Http.Headers;
using System.Text;

namespace Crosslog.Crossdesk360.API.DI
{
    public static class Extensions
    {
        public static void ConfigureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwagger();
            services.AddHttpClient();

            // Cache service configuration
            RedisOptions? redisOptions = new RedisOptions
            {
                Host = configuration["RedisOptions:Host"],
                User = configuration["RedisOptions:User"],
                Password = configuration["RedisOptions:Password"],
                Port = Convert.ToInt32(configuration["RedisOptions:Port"])
            };
            services.AddCacheService(redisOptions);


            // DI for Infrastructure and Application layers
            services.AddInfrastructure(configuration);
            services.AddApplication();

            // JWT Authentication setup
            services.AddAuthentication(configuration);

            //cors
            services.AddCors(configuration);
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddRefit(configuration);

            services.AddScoped<IFileService, FileService>();
        }

        public static void AddAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:ValidIssuer"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"])),
                    ClockSkew = TimeSpan.Zero
                };
            });
        }
        public static void AddCors(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddCors(opt =>
            {
                opt.AddPolicy(name: "AppCors", configurePolicy: builder =>
                {
                    builder.WithOrigins("http://localhost:1776", "http://localhost:5173", "https://localhost:7185")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
        }

        public static void AddRefit(this IServiceCollection services, IConfiguration configuration)
        {
            var provider = services.BuildServiceProvider();
            var userContext = provider.GetRequiredService<IUserContext>();

            services
               .AddRefitClient<IFinishParcelingService>()
               .ConfigureHttpClient(c => c.BaseAddress = new Uri(configuration["ExternalUrls:WarehouseBaseUrl"]!));
            services
               .AddRefitClient<IWsShippingCalendarExternalApiService>()
               .ConfigureHttpClient(c => c.BaseAddress = new Uri(configuration["SoapBaseUrls:WsShippingCalendar"]!));
            services
               .AddRefitClient<IPrintService>()
               .ConfigureHttpClient(c => c.BaseAddress = new Uri(configuration["ExternalUrls:PrinterBaseUrl"]!));
            services
               .AddRefitClient<ISupportService>()
               .ConfigureHttpClient(c =>
               {
                   c.BaseAddress = new Uri(configuration["ExternalUrls:SupportBaseUrl"]!);
                   c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userContext.AccessToken);
               });
            services
               .AddRefitClient<IUserExternalAPIService>()
               .ConfigureHttpClient(c =>
               {
                   c.BaseAddress = new Uri(configuration["APIGatewayURL"]!);
                   c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userContext.AccessToken);
               });
            services.AddHttpClient("WsShipment", c =>
            {
                c.BaseAddress = new Uri(configuration["SoapBaseUrls:WsShipment"]!);
            });
            services.AddHttpClient("WsDocument", c =>
            {
                c.BaseAddress = new Uri(configuration["SoapBaseUrls:WsDocument"]!);
            });
            services.AddHttpClient("WsPrinter", c =>
            {
                c.BaseAddress = new Uri(configuration["ExternalUrls:PrinterBaseUrl"]!);
            });
            services.AddHttpClient("WsCartography", c =>
            {
                c.BaseAddress = new Uri(configuration["SoapBaseUrls:WsCartography"]!);
            });
            services.AddHttpClient("WsTracking", c =>
            {
                c.BaseAddress = new Uri(configuration["SoapBaseUrls:WsTracking"]!);
            });
        }

        public static void AddSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Crossdesk360 API",
                    Version = "v1"
                });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Description = "Enter your token without 'Bearer ' prefix. Example: 'abcdef12345'."
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
            });
        }

        public static void ConfigureHealthChecks(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHealthChecks()
                .AddMySql(configuration.GetConnectionString("CrossAccess"), healthQuery: "select 1", name: "MySQL", failureStatus: HealthStatus.Unhealthy)
                .AddRedis(GetRedisConnectionString(configuration), "Redis", HealthStatus.Unhealthy);

            services.AddHealthChecksUI(opt =>
            {
                opt.SetEvaluationTimeInSeconds(1800); //time in seconds between check    
                opt.MaximumHistoryEntriesPerEndpoint(10); //maximum history of checks    
                opt.SetApiMaxActiveRequests(1); //api requests concurrency    
                opt.AddHealthCheckEndpoint("Crossdesk360 API", "/api/health"); //map health check api    

            }).AddInMemoryStorage();
        }

        private static string GetRedisConnectionString(IConfiguration configuration)
        {
            return string.IsNullOrWhiteSpace(configuration["RedisOptions:Password"])
                    ? $"{configuration["RedisOptions:Host"]}:{configuration["RedisOptions:Port"]},abortConnect=false"
                    : $"{configuration["RedisOptions:Host"]}:{configuration["RedisOptions:Port"]},password={configuration["RedisOptions:Password"]},abortConnect=false";
        }
    }
}
