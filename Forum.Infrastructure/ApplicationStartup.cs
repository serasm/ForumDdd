using Forum.Infrastructure.Database;
using Forum.Infrastructure.Domain;
using Forum.Infrastructure.Processing;
using Microsoft.Extensions.DependencyInjection;

namespace Forum.Infrastructure
{
    public class ApplicationStartup
    {
        public static void Initialize(
            IServiceCollection services,
            string connectionString
            )
        {
            services = DataAccessModule.RegisterModule(services, connectionString);
            services = DomainModule.RegisterModule(services);
            services = ProcessingModule.RegisterModule(services);
        }
    }
}
