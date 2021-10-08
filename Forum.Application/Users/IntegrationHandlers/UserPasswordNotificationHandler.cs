using Forum.Application.Configuration.Password;
using Forum.Application.Configuration.Processing;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class UserPasswordNotificationHandler : INotificationHandler<UserPasswordNotification>
    {
        private readonly IPasswordGenerator _passwordGenerator;
        private readonly ICommandsScheduler _commandsScheduler;

        public UserPasswordNotificationHandler(
            IPasswordGenerator passwordGenerator,
            ICommandsScheduler commandsScheduler
            )
        {
            this._passwordGenerator = passwordGenerator;
            this._commandsScheduler = commandsScheduler;
        }

        public async Task Handle(UserPasswordNotification notification, CancellationToken cancellationToken)
        {
            Console.WriteLine("Generowanie hasla");
            // generate password
            var passwd = this._passwordGenerator.Generate();

            await this._commandsScheduler.EnqueueAsync(new SetFirstUserPasswordCommand(
                Guid.NewGuid(),
                notification.DomainEvent.UniqueUserId,
                passwd));
        }
    }
}
