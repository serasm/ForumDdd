using Forum.Application.Configuration.Commands;
using Forum.Domain.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class MarkUserAsWelcomedCommandHandler : ICommandHandler<MarkUserAsWelcomedCommand, Unit>
    {
        private readonly IUserRepository _userRepository;

        public MarkUserAsWelcomedCommandHandler(
            IUserRepository userRepository
            )
        {
            this._userRepository = userRepository;
        }

        public async Task<Unit> Handle(MarkUserAsWelcomedCommand notification, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByUniqueIdAsync(notification.UniqueUserId);

            user.MarkAsWelcomed();

            return Unit.Value;
        }
    }
}
