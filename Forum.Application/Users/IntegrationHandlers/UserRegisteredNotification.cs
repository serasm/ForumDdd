using Forum.Application.Configuration.DomainEvents;
using Forum.Domain.User.Events;
using Newtonsoft.Json;
using System;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class UserRegisteredNotification : DomainEventNotificationBase<UserRegisteredEvent>
    {
        public Guid UniqueUserId { get; }

        public UserRegisteredNotification(
            UserRegisteredEvent domainEvent
            ) : base(domainEvent)
        {
            this.UniqueUserId = domainEvent.UniqueUserId;
        }

        [JsonConstructor]
        public UserRegisteredNotification(
            Guid uniqueUserId
            ) : base(null)
        {
            this.UniqueUserId = uniqueUserId;
        }
    }
}
