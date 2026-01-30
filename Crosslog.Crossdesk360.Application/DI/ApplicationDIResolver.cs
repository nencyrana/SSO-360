using Crosslog.Crossdesk360.Application.Behaviour;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Crosslog.Crossdesk360.Application.DI
{
    public static class ApplicationDIResolver
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            MediatRServiceConfiguration configuration = new();
            configuration.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            configuration.AddOpenBehavior(typeof(RequestLoggingPipelineBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(EnrichReponseBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            services.AddMediatR(configuration);
            services.AddValidatorsFromAssembly(AssemblyReference.Assembly, includeInternalTypes: true);

            return services;
        }
    }
}
