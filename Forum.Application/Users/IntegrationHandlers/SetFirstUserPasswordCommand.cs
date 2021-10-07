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
            Guid uniqueUserId,
            string passwd
            ) : base(id)
        {
            this.UniqueUserId = uniqueUserId;
            this.Password = passwd;
        }
    }
}
