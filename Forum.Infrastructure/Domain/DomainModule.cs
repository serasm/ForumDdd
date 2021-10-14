using Autofac;
using Forum.Application.Configuration.Password;
using Forum.Application.Users.DomainServices;
using Forum.Domain.User;

namespace Forum.Infrastructure.Domain
{
    public class DomainModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<PasswordGenerator>()
                .As<IPasswordGenerator>()
                .InstancePerLifetimeScope();

            builder.RegisterType<EmailAddressUniqueChecker>()
                .As<IEmailAddressUniqueChecker>()
                .InstancePerLifetimeScope();
        }
    }
}
