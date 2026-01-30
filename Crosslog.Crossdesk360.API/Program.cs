using Crosslog.Crossdesk360.API.DI;
using Crosslog.Crossdesk360.Common.Shared;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

public class Program
{
    public static void Main(string[] args)
    {
        CreateWebApplication(args).Run();
    }

    public static WebApplication CreateWebApplication(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var env = builder.Environment;

        var configuration = builder.Configuration.SetBasePath(env.ContentRootPath)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        builder.Services.AddOptions<MailSettings>()
    .Bind(builder.Configuration.GetSection("MailSettings"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

        builder.Services.ConfigureServices(configuration);
        builder.Services.ConfigureHealthChecks(configuration);

        var app = builder.Build();

        // Enable exception page only in development
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseCors("AppCors");

        app.MapControllers();

        app.MapHealthChecks("/api/health", new HealthCheckOptions
        {
            Predicate = _ => true,
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.UseHealthChecksUI(options =>
        {
            options.UIPath = "/healthcheck-ui";
            // options.AddCustomStylesheet("./HealthCheck/Custom.css");
        });
        app.UseStaticFiles();
        return app;
    }
}
