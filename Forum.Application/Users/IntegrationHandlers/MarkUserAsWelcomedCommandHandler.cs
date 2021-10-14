using Forum.Application.Configuration.Commands;
using Forum.Domain.User;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class MarkUserAsWelcomedCommandHandler : IRequestHandler<MarkUserAsWelcomedCommand, Unit>
    {
        private readonly IUsersRepository _userRepository;

        public MarkUserAsWelcomedCommandHandler(
            IUsersRepository userRepository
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
