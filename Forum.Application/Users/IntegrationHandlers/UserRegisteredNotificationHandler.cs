using Forum.Application.Configuration.DomainEvents;
using Forum.Application.Configuration.Emails;
using Forum.Application.Configuration.Processing;
using Forum.Domain.User.Events;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class UserRegisteredNotificationHandler : INotificationHandler<UserRegisteredNotification>
    {
        private readonly ICommandsScheduler _commandsScheduler;
        private readonly IEmailSender _emailSender;

        public UserRegisteredNotificationHandler(
            ICommandsScheduler commandsScheduler,
            IEmailSender emailSender
            )
        {
            this._commandsScheduler = commandsScheduler;
            this._emailSender = emailSender;
        }

        public async Task Handle(UserRegisteredNotification notification, CancellationToken cancellationToken)
        {
            Console.WriteLine("Wysylanie maila");
            await this._emailSender.SendEmail();

            await this._commandsScheduler.EnqueueAsync(new MarkUserAsWelcomedCommand(
                Guid.NewGuid(),
                notification.UserUniqueId));
        }
    }
}
