using Crosslog.Crossdesk.Gateway.Middleware;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Serilog;
using Serilog.Formatting.Compact;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture) // Specify IFormatProvider
    .WriteTo.File(
     formatter: new CompactJsonFormatter(),
        path: "gatway_logs/log-.json",                   // log file path
        rollingInterval: RollingInterval.Day,    // new file per day
        retainedFileCountLimit: 10,              // keep last 10 files
        shared: true
    )
    .CreateLogger();
builder.Host.UseSerilog();

// Configuration setup
builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"ocelot.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Register Ocelot
builder.Services.AddOcelot(builder.Configuration);

// Register CORS using settings
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AppCors", policy =>
    {
        policy.WithOrigins(allowedOrigins!)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

WebApplication? app = builder.Build();

app.UseHttpsRedirection();

app.UseCors("AppCors");


app.UseSerilogRequestLogging(); // request/response logging

// ✅ Use custom logging middleware
app.UseMiddleware<RequestResponseLoggingMiddleware>();

await app.UseOcelot();
await app.RunAsync();
