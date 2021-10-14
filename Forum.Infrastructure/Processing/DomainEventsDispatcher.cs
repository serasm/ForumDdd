using Autofac;
using Autofac.Core;
using Forum.Application.Configuration.DomainEvents;
using Forum.Domain.Shared.Business;
using Forum.Domain.Shared.Events;
using Forum.Infrastructure.Database;
using Forum.Infrastructure.Processing.ExternalServicesCommands;
using MediatR;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Processing
{
    public class DomainEventsDispatcher : IDomainEventsDispatcher
    {
        private readonly IMediator _mediator;
        private readonly ILifetimeScope _scope;
        private readonly UsersContext _usersContext;

        public DomainEventsDispatcher(
            IMediator mediator,
            ILifetimeScope scope,
            UsersContext usersContext
            )
        {
            this._mediator = mediator;
            this._scope = scope;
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

            var domainEventNotifications = new List<IDomainEventNotification<IDomainEvent>>();
            foreach (var domainEvent in domainEvents)
            {
                Type domainEvenNotificationType = typeof(IDomainEventNotification<>);
                var domainNotificationWithGenericType = domainEvenNotificationType.MakeGenericType(domainEvent.GetType());
                var domainNotification = _scope.ResolveOptional(domainNotificationWithGenericType, new List<Parameter>
                {
                    new NamedParameter("domainEvent", domainEvent)
                });

                var test = domainNotification.GetType();

                if (domainNotification != null)
                {
                    domainEventNotifications.Add(domainNotification as IDomainEventNotification<IDomainEvent>);
                }
            }

            domainEntities.ForEach(entity => entity.Entity.ClearDomainEvents());

            var tasks = domainEvents
                .Select(async (domainEvent) =>
                {
                    await _mediator.Publish(domainEvent);
                });

            await Task.WhenAll(tasks);
            
            foreach(var domainEventNotification in domainEventNotifications)
            {
                string notificationType = domainEventNotification.GetType().FullName;
                string data = JsonConvert.SerializeObject(domainEventNotification);
                ExternalServicesMessage externalServices = new ExternalServicesMessage(
                    domainEventNotification.DomainEvent.OccuredOn,
                    notificationType,
                    data
                    );

                this._usersContext.ExternalServicesMessages.Add(externalServices);
            }
        }
    }
}
