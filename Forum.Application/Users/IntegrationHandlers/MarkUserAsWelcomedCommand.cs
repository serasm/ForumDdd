using Forum.Application.Configuration.Commands;
using MediatR;
using System;
using System.Text.Json.Serialization;

namespace Forum.Application.Users.IntegrationHandlers
{
    public class MarkUserAsWelcomedCommand : InternalCommandBase<Unit>
    {
        public Guid UniqueUserId { get; }

        [JsonConstructor]
        public MarkUserAsWelcomedCommand(
            Guid id,
            Guid uniqueUserId
            ) : base(id)
        {
            UniqueUserId = uniqueUserId;
        }
    }
}
