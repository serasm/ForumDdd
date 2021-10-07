using MediatR;
using System;

namespace Forum.Domain.Shared.Events
{
    public interface IDomainEvent : INotification
    {
        DateTime OccuredOn { get; }
    }
}
