using System;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Forum.Infrastructure.Database;
using Forum.Infrastructure.Domain;
using Forum.Infrastructure.Emails;
using Forum.Infrastructure.Processing;
using Forum.Infrastructure.Processing.ExternalServicesCommands;
using Forum.Infrastructure.Processing.InternalCommands;
using Forum.Infrastructure.Quartz;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Quartz.Impl;

namespace Forum.Infrastructure
{
    public class ApplicationStartup
    {
        public static void Initialize(
            ContainerBuilder container,
            string connectionString,
            bool runQuartz = true)
        {
            if (runQuartz)
            {
                StartQuartz(connectionString);
            }

            CreateAutofacServiceProvider(
                container,
                connectionString);
        }

        private static void CreateAutofacServiceProvider(
            ContainerBuilder container,
            string connectionString)
        {
            container.RegisterModule(new DataAccessModule(connectionString));
            container.RegisterModule(new MediatorModule());
            container.RegisterModule(new DomainModule());
            container.RegisterModule(new EmailModule());
            container.RegisterModule(new ProcessingModule());

            /*container.RegisterType<CompositionRoot>()
                .As<ICompositionRoot>()
                .InstancePerLifetimeScope();*/
        }

        private static void StartQuartz(
            string connectionString)
        {
            var schedulerFactory = new StdSchedulerFactory();
            var scheduler = schedulerFactory.GetScheduler().GetAwaiter().GetResult();

            var container = new ContainerBuilder();

            container.RegisterModule(new QuartzModule());
            container.RegisterModule(new DataAccessModule(connectionString));
            container.RegisterModule(new MediatorModule());
            container.RegisterModule(new DomainModule());
            container.RegisterModule(new EmailModule());
            container.RegisterModule(new ProcessingModule());

            container.Register(c =>
            {
                var dbContextOptionsBuilder = new DbContextOptionsBuilder<UsersContext>();
                dbContextOptionsBuilder.UseSqlServer(connectionString);

                return new UsersContext(dbContextOptionsBuilder.Options);
            }).AsSelf().InstancePerLifetimeScope();

            scheduler.JobFactory = new JobFactory(container.Build());

            scheduler.Start().GetAwaiter().GetResult();

            var processOutboxJob = JobBuilder.Create<ProcessExternalServicesCommandsJob>().Build();
            var trigger =
                TriggerBuilder
                    .Create()
                    .StartNow()
                    //.WithCronSchedule("0/15 * * ? * *")
                    .Build();

            scheduler.ScheduleJob(processOutboxJob, trigger).GetAwaiter().GetResult();

            var processInternalCommandsJob = JobBuilder.Create<ProcessInternalCommandsJob>().Build();
            var triggerCommandsProcessing =
                TriggerBuilder
                    .Create()
                    .StartNow()
                    //.WithCronSchedule("0/15 * * ? * *")
                    .Build();
            scheduler.ScheduleJob(processInternalCommandsJob, triggerCommandsProcessing).GetAwaiter().GetResult();
        }
    }
}
