using Forum.Domain.Shared.Events;
using System;

namespace Forum.Domain.User.Events
{
    public class UserRegisteredEvent : DomainEventBase
    {
        public Guid UniqueUserId { get; set; }

        public UserRegisteredEvent(
            Guid uniqueUserId
            )
        {
            this.UniqueUserId = uniqueUserId;
        }
    }
}
