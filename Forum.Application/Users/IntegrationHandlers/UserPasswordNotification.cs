using Forum.Application.Configuration.DomainEvents;
using Forum.Domain.User.Events;
using System;
using System.Text.Json.Serialization;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class UserPasswordNotification : DomainEventNotificationBase<UserPasswordEvent>
    {
        public Guid UserUniqueId;

        public UserPasswordNotification(
            UserPasswordEvent domainEvent
            ) : base(domainEvent)
        {
            this.UserUniqueId = domainEvent.UniqueUserId;
        }

        [JsonConstructor]
        public UserPasswordNotification(
            Guid userUniqueId
            ) : base(null)
        {
            this.UserUniqueId = userUniqueId;
        }
    }
}
