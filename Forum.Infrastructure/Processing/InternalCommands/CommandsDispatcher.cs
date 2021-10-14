using Forum.Application.Users.IntegrationHandlers;
using Forum.Infrastructure.Database;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Reflection;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Processing.InternalCommands
{
    public class CommandsDispatcher : ICommandsDispatcher
    {
        private readonly IMediator _mediator;
        private readonly UsersContext _usersContext;

        public CommandsDispatcher(
            IMediator mediator,
            UsersContext usersContext)
        {
            this._mediator = mediator;
            this._usersContext = usersContext;
        }

        public async Task DispatchCommandAsync(Guid id)
        {
            var internalCommand = await this._usersContext.InternalCommands.SingleOrDefaultAsync(x => x.Id == id);

            Type type = Assembly.GetAssembly(typeof(MarkUserAsWelcomedCommand)).GetType(internalCommand.Type);
            dynamic command = JsonConvert.DeserializeObject(internalCommand.Data, type);

            internalCommand.ProcessedDate = DateTime.UtcNow;

            await this._mediator.Send(command);
        }
    }
}
