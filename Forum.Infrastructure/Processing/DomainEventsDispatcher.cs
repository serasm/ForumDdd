using Forum.Application;
using Forum.Application.Configuration.DomainEvents;
using Forum.Domain.Shared.Business;
using Forum.Domain.Shared.Events;
using Forum.Infrastructure.Database;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Processing
{
    public class DomainEventsDispatcher : IDomainEventsDispatcher
    {
        private readonly IMediator _mediator;
        private readonly UsersContext _usersContext;

        public DomainEventsDispatcher(
            IMediator mediator,
            UsersContext usersContext
            )
        {
            this._mediator = mediator;
            this._usersContext = usersContext;
        }

        public async Task DispatchEventsAsync()
        {
            var domainEntities = this._usersContext.ChangeTracker
                .Entries<Entity>()
                .Where(s => s.Entity.DomainEvents != null && s.Entity.DomainEvents.Any())
                .ToList();

            var domainEvents = domainEntities
                .SelectMany(s => s.Entity.DomainEvents)
                .ToList();

            domainEntities.ForEach(entity => entity.Entity.ClearDomainEvents());

            var tasks = domainEvents
                .Select(async (domainEvent) =>
                {
                    var genericDispatcherType = typeof(DomainEventNotificationBase<>).MakeGenericType(domainEvent.GetType());

                    var domainEventImp = Assembly
                        .GetAssembly(typeof(EntryPoint))
                        .GetTypes()
                        .Single(myType => myType.IsClass && !myType.IsAbstract && myType.IsSubclassOf(genericDispatcherType));

                    if (domainEventImp != null)
                    {
                        var domainEventNotification = Activator.CreateInstance(domainEventImp, domainEvent);
                        await _mediator.Publish(domainEventNotification);
                    }
                });

            await Task.WhenAll(tasks);
        }
    }
}
