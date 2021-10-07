using Forum.Application.Configuration.Password;
using Forum.Application.Users.DomainServices;
using Forum.Domain.User;
using Microsoft.Extensions.DependencyInjection;

namespace Forum.Infrastructure.Domain
{
    public class DomainModule
    {
        public static IServiceCollection RegisterModule(
            IServiceCollection services
            )
        {
            services.AddTransient<IEmailAddressUniqueChecker, EmailAddressUniqueChecker>();
            services.AddTransient<IPasswordGenerator, PasswordGenerator>();

            return services;
        }
    }
}
