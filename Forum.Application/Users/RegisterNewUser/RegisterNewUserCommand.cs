using Forum.Application.Configuration.Commands;
using System;

namespace Forum.Application.Users.RegisterNewUser
{
    public class RegisterNewUserCommand : InternalCommandBase<RegisteredUserDataDto>
    {
        public Guid Id { get; }
        public string Email { get; }
        public string UserName { get; }

        public RegisterNewUserCommand(
            Guid id,
            string email,
            string userName
            ) : base(id)
        {
            this.Id = id;
            this.Email = email;
            this.UserName = userName;
        }
    }
}
