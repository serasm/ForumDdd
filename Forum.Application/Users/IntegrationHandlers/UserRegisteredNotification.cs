using Forum.Application.Configuration.DomainEvents;
using Forum.Domain.User.Events;
using Newtonsoft.Json;
using System;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class UserRegisteredNotification : DomainEventNotificationBase<UserRegisteredEvent>
    {
        public Guid UserUniqueId;

        public UserRegisteredNotification(
            UserRegisteredEvent domainEvent
            ) : base(domainEvent)
        {
            UserUniqueId = domainEvent.UniqueUserId;
        }

        [JsonConstructor]
        public UserRegisteredNotification(
            Guid userUniqueId
            ) : base(null)
        {
            this.UserUniqueId = userUniqueId;
        }
    }
}
