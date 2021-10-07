using Forum.Application.Configuration.DomainEvents;
using Forum.Domain.User.Events;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class UserPasswordNotification : DomainEventNotificationBase<UserPasswordEvent>
    {
        public Guid UniqueUserId { get; }

        public UserPasswordNotification(
            UserPasswordEvent domainEvent
            ) : base(domainEvent)
        {
            this.UniqueUserId = domainEvent.UniqueUserId;
        }

        [JsonConstructor]
        public UserPasswordNotification(
            Guid uniqueUserId
            ) : base(null)
        {
            this.UniqueUserId = uniqueUserId;
        }
    }
}
