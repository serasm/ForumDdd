using Forum.Application.Configuration.Commands;
using Forum.Domain.User;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class SetFirstUserPasswordCommandHandler : ICommandHandler<SetFirstUserPasswordCommand, Unit>
    {
        private readonly IUserRepository _userRepository;

        public SetFirstUserPasswordCommandHandler(
            IUserRepository userRepository
            )
        {
            this._userRepository = userRepository;
        }

        public async Task<Unit> Handle(SetFirstUserPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await this._userRepository.GetByUniqueIdAsync(request.UniqueUserId);

            user.ChangePassword(request.Password);

            return Unit.Value;
        }
    }
}
