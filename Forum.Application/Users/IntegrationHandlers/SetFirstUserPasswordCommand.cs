using Forum.Application.Configuration.Commands;
using MediatR;
using Newtonsoft.Json;
using System;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class SetFirstUserPasswordCommand : InternalCommandBase<Unit>
    {
        public Guid UniqueUserId { get; }
        public string Password { get; }

        [JsonConstructor]
        public SetFirstUserPasswordCommand(
            Guid id,
            string password,
            Guid uniqueUserId
            ) : base(id)
        {
            this.UniqueUserId = uniqueUserId;
            this.Password = password;
        }
    }
}
