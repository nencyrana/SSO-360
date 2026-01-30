using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Infrastructure.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Crosslog.Crossdesk360.Infrastructure.DI
{
    public static class InfrastructureDIResolver
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<GlobalCustomerDbContext>(options => options.UseMySQL(configuration.GetConnectionString("GlobalCustomer")!));
            services.AddDbContext<CrossAccessDbContext>(options => options.UseMySQL(configuration.GetConnectionString("CrossAccess")!));
            services.AddDbContext<CarrierPlateformDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("CarrierPlateform")));
            services.AddDbContext<GlobalToolsDbContext>(options => options.UseMySQL(configuration.GetConnectionString("GlobalTools")!));
            services.AddDbContext<CrossFlowDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("CrossFlow")));
            services.AddDbContext<CrossDocumentDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("CrossDocument")));


            services.RegisterServices();

            //services.AddScoped<IReturnService, ReturnService>();
            //services.AddScoped<IParcelingService, ParcelingService>();
            //services.AddScoped<IMessageService, MessageService>();
            //services.AddScoped<ILocalizationService, LocalizationService>();
            //services.AddScoped<IWarehouseService, WarehouseService>();
            //services.AddScoped<IApplicationService, ApplicationService>();
            //services.AddScoped<IMenuService, MenuService>();
            //services.AddScoped<IExpeditionService, ExpeditionService>();
            //services.AddScoped<IToolsService, ToolsService>();
            //services.AddScoped<IAuthService, AuthService>();
            //services.AddScoped<IPrinterService, PrinterService>();
            //services.AddScoped<IOrderService, OrderService>();
            //services.AddScoped<IQuickAccessService, QuickAccessService>();
            //services.AddScoped<ITicketService, TicketService>();
            //services.AddScoped<IPersonsService, PersonsService>();
            //services.AddScoped<IEasyColisService, EasyColisService>();
            //services.AddScoped<IProductService, ProductService>();
            //services.AddScoped<IGlobalCustomerService, GlobalCustomerService>();
            //services.AddScoped<ISoapRequestService, SoapRequestService>();
            //services.AddScoped<IStockSupportService, StockSupportService>();
            //services.AddScoped<IOrderSharedService, OrderSharedService>();
            //services.AddScoped<IImportOrderService, ImportOrderService>();
            //services.AddScoped<IIncidentService, IncidentService>();
            //services.AddScoped<IPreparationService, PreparationService>();
            //services.AddScoped<IAccueilService, AccueilService>();
            //services.AddScoped<IDockingService, DockingService>();
            //services.AddScoped<IRepartitionService, RepartitionService>();
            //services.AddScoped<IHelperService, HelperService>();
            //services.AddScoped<ICustomExceptionService, CustomExceptionService>();
            //services.AddScoped<IWsShipmentService, WsShipmentService>();
            //services.AddScoped<ICollectService, CollectService>();
            //services.AddScoped<ISupplierArrivalService, SupplierArrivalService>();
			//services.AddScoped<IGlobalCustomerRepository, GlobalCustomerRepository>();
            //services.AddScoped<ICrossAccessRepository, CrossAccessRepository>();
            //services.AddScoped<ICarrierPlateformRepository, CarrierPlateformRepository>();
            //services.AddScoped<ICrossFlowRepository, CrossFlowRepository>();
            //services.AddScoped<ICrossDocumentRepository, CrossDocumentRepository>();

            return services;
        }

        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            var infrastructureAssembly = typeof(InfrastructureDIResolver).Assembly;
            var applicationAssembly = typeof(IGlobalCustomerRepository).Assembly;

            var registeredTypes = infrastructureAssembly.GetTypes()
                                    .Where(t => !t.IsAbstract && t.IsClass)
                                    .Where(t =>
                                        t.GetInterfaces().Any(i =>
                                            i.Assembly == applicationAssembly &&
                                            (i.Name.EndsWith("Repository", StringComparison.InvariantCulture) || i.Name.EndsWith("Service", StringComparison.InvariantCulture)) &&
                                            i.IsAssignableFrom(t)))
                                    .ToList();


            foreach (var type in registeredTypes)
            {
                var @interface = type.GetInterfaces()
                                 .FirstOrDefault(i => i.Assembly == applicationAssembly &&
                                 (i.Name.EndsWith("Repository", StringComparison.InvariantCulture) || i.Name.EndsWith("Service", StringComparison.InvariantCulture)));

                if (@interface != null)
                {
                    services.AddScoped(@interface, type);
                    Console.WriteLine($"✅ Registered: {@interface.Name} -> {type.Name}");
                }
            }

            return services;
        }
    }
}
