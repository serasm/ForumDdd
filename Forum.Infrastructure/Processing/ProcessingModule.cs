using Forum.Application.Configuration.Processing;
using Microsoft.Extensions.DependencyInjection;

namespace Forum.Infrastructure.Processing
{
    public class ProcessingModule
    {
        public static IServiceCollection RegisterModule(
            IServiceCollection services
            )
        {
            services.AddTransient<ICommandsScheduler, CommandsScheduler>();
            services.AddTransient<IDomainEventsDispatcher, DomainEventsDispatcher>();

            return services;
        }
    }
}
