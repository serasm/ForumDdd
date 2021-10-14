using System.Reflection;
using Autofac;
using Forum.Application;
using Forum.Application.Configuration.Commands;
using Forum.Application.Configuration.DomainEvents;
using Forum.Application.Configuration.Processing;
using Forum.Infrastructure.Processing.InternalCommands;
using MediatR;

namespace Forum.Infrastructure.Processing
{
    public class ProcessingModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<CompositionRoot>()
                .As<ICompositionRoot>()
                .InstancePerLifetimeScope();

            builder.RegisterType<CommandsExecutor>()
                .As<ICommandsExecutor>()
                .InstancePerLifetimeScope();

            builder.RegisterType<DomainEventsDispatcher>()
                .As<IDomainEventsDispatcher>()
                .InstancePerLifetimeScope();

            builder.RegisterAssemblyTypes(typeof(EntryPoint).GetTypeInfo().Assembly)
                .AsClosedTypesOf(typeof(IDomainEventNotification<>)).InstancePerDependency();

            builder.RegisterGenericDecorator(
                typeof(DomainEventsDispatcherNotificationHandlerDecorator<>),
                typeof(INotificationHandler<>));

            builder.RegisterGenericDecorator(
                typeof(UnitOfWorkCommandHandlerWithResultDecorator<,>),
                typeof(IRequestHandler<,>));

            builder.RegisterType<CommandsDispatcher>()
                .As<ICommandsDispatcher>()
                .InstancePerLifetimeScope();

            builder.RegisterType<CommandsScheduler>()
                .As<ICommandsScheduler>()
                .InstancePerLifetimeScope();
        }
    }
}
