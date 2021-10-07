using Forum.Application.Configuration.Data;
using Forum.Domain.Shared.Database;
using Forum.Domain.User;
using Forum.Infrastructure.Domain;
using Forum.Infrastructure.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Forum.Infrastructure.Database
{
    public class DataAccessModule
    {
        public static IServiceCollection RegisterModule(
            IServiceCollection services,
            string connectionString
            )
        {
            services.AddTransient<ISqlConnectionFactory>(s => new SqlConnectionFactory(connectionString));

            services.AddTransient<IUnitOfWork, UnitOfWork>();

            services.AddTransient<IUserRepository, UsersRepository>();

            services.AddDbContext<UsersContext>(
                options => options.UseSqlServer(
                    connectionString, 
                    b => b.MigrationsAssembly(typeof(DataAccessModule).Assembly.FullName)
                ));

            return services;
        }
    }
}
