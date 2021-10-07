using System;

namespace Forum.Domain.Shared.Events
{
    public class DomainEventBase : IDomainEvent
    {
        public DomainEventBase()
        {
            this.OccuredOn = DateTime.Now;
        }

        public DateTime OccuredOn { get; }
    }
}
