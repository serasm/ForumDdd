using Forum.Domain.Shared.Events;
using System;

namespace Forum.Domain.User.Events
{
    public class UserPasswordEvent : DomainEventBase
    {
        public Guid UniqueUserId { get; }

        public UserPasswordEvent(
            Guid uniqueUserId
            )
        {
            this.UniqueUserId = uniqueUserId;
        }
    }
}
