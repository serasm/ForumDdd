using Forum.Domain.Shared.Events;
using Newtonsoft.Json;
using System;

namespace Forum.Application.Configuration.DomainEvents
{
    public class DomainEventNotificationBase : IDomainEventNotification
    {
        public Guid Id { get; }

        public DomainEventNotificationBase()
        {
            this.Id = Guid.NewGuid();
        }

        protected DomainEventNotificationBase(Guid id)
        {
            this.Id = id;
        }
    }

    public class DomainEventNotificationBase<T> : IDomainEventNotification<T> where T : IDomainEvent
    {
        [JsonIgnore]
        public T DomainEvent { get; }

        public Guid Id { get; }

        public DomainEventNotificationBase(
            T domainEvent
            )
        {
            this.Id = Guid.NewGuid();
            this.DomainEvent = domainEvent;
        }

        protected DomainEventNotificationBase(Guid id)
        {
            this.Id = id;
        }
    }
}
