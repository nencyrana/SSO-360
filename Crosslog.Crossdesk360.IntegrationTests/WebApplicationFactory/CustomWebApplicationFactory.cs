using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Infrastructure.DataContext;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Crosslog.Crossdesk360.IntegrationTests.WebApplicationFactory
{
    public class CustomWebApplicationFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint> where TEntryPoint : class
    {

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development"); // Optional: use a dedicated environment
            builder.ConfigureServices(services =>
            {
                // Remove the existing CrossAccessDbContext registration
                var crossAccessDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<CrossAccessDbContext>));
                if (crossAccessDescriptor != null)
                    services.Remove(crossAccessDescriptor);

                // Remove the existing GlobalCustomerDbContext registration
                var globalCustomerDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<GlobalCustomerDbContext>));
                if (globalCustomerDescriptor != null)
                    services.Remove(globalCustomerDescriptor);

                // Register in-memory versions
                services.AddDbContext<CrossAccessDbContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryDb_CrossAccess").EnableSensitiveDataLogging();
                    options.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning));
                });

                services.AddDbContext<GlobalCustomerDbContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryDb_GlobalCustomer").EnableSensitiveDataLogging();
                    options.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning));
                });
                services.AddControllers().AddNewtonsoftJson();
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "TestScheme";
                    options.DefaultChallengeScheme = "TestScheme";
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("TestScheme", options => { });
                var sp = services.BuildServiceProvider();

                using var scope = sp.CreateScope();
                var scopedServices = scope.ServiceProvider;

                var crossAccessDb = scopedServices.GetRequiredService<CrossAccessDbContext>();
                var globalCustomerDb = scopedServices.GetRequiredService<GlobalCustomerDbContext>();

                crossAccessDb.Database.EnsureCreated();
                globalCustomerDb.Database.EnsureCreated();

                DatabaseSeedHelper.SeedCrossAccessData(crossAccessDb);
                DatabaseSeedHelper.SeedGlobalCustomerData(globalCustomerDb);
            });

        }

        
    }
}

