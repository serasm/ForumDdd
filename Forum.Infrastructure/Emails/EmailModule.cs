using Autofac;
using Forum.Application.Configuration.Emails;
using Module = Autofac.Module;

namespace Forum.Infrastructure.Emails
{
    internal class EmailModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<EmailSender>()
                    .As<IEmailSender>()
                    .InstancePerLifetimeScope();
        }
    }
}
