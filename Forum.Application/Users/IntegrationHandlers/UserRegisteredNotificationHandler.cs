using Forum.Application.Configuration.DomainEvents;
using Forum.Application.Configuration.Processing;
using Forum.Domain.User.Events;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class UserRegisteredNotificationHandler : INotificationHandler<DomainEventNotificationBase<UserRegisteredEvent>>
    {
        private readonly ICommandsScheduler _commandsScheduler;

        public UserRegisteredNotificationHandler(
            ICommandsScheduler commandsScheduler
            )
        {
            this._commandsScheduler = commandsScheduler;
        }

        public async Task Handle(DomainEventNotificationBase<UserRegisteredEvent> notification, CancellationToken cancellationToken)
        {
            Console.WriteLine("Wysylanie maila");
            // TODO: Send welcome e-mail to registered user

            await this._commandsScheduler.EnqueueAsync(new MarkUserAsWelcomedCommand(
                Guid.NewGuid(),
                notification.DomainEvent.UniqueUserId));
        }
    }
}
