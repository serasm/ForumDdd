using Forum.Application.Configuration.Queries;
using Forum.Domain.Shared.Database;
using Forum.Domain.User;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Application.Users.RegisterNewUser
{
    public class RegisterNewUserQueryHandler : IQueryHandler<RegisterNewUserQuery, RegisteredUserDataDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailAddressUniqueChecker _emailAddressUniqueChecker;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterNewUserQueryHandler(
            IUserRepository userRepository,
            IEmailAddressUniqueChecker emailAddressUniqueChecker,
            IUnitOfWork unitOfWork
            )
        {
            this._userRepository = userRepository;
            this._emailAddressUniqueChecker = emailAddressUniqueChecker;
            this._unitOfWork = unitOfWork;
        }

        public async Task<RegisteredUserDataDto> Handle(RegisterNewUserQuery request, CancellationToken cancellationToken)
        {
            var user = User.Register(request.Email, request.UserName, this._emailAddressUniqueChecker);

            await this._userRepository.AddAsync(user);

            await this._unitOfWork.CommitAsync(cancellationToken);

            return new RegisteredUserDataDto(user.Id);
        }
    }
}
