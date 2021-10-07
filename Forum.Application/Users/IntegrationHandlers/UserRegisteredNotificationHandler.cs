using Forum.Application.Configuration.Processing;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class UserRegisteredNotificationHandler : INotificationHandler<UserRegisteredNotification>
    {
        private readonly ICommandsScheduler _commandsScheduler;

        public UserRegisteredNotificationHandler(
            ICommandsScheduler commandsScheduler
            )
        {
            this._commandsScheduler = commandsScheduler;
        }

        public async Task Handle(UserRegisteredNotification notification, CancellationToken cancellationToken)
        {
            // TODO: Send welcome e-mail to registered user

            await this._commandsScheduler.EnqueueAsync(new MarkUserAsWelcomedCommand(
                Guid.NewGuid(), 
                notification.UniqueUserId));
        }
    }
}
