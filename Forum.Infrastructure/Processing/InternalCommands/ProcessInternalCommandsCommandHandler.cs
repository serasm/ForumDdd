using Dapper;
using Forum.Application.Configuration.Commands;
using Forum.Application.Configuration.Data;
using Forum.Application.Configuration.DomainEvents;
using MediatR;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Processing.InternalCommands
{
    internal class ProcessInternalCommandsCommandHandler : IRequestHandler<ProcessInternalCommandsCommand, Unit>
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;
        private readonly ICommandsExecutor _commandsExecutor;

        public ProcessInternalCommandsCommandHandler(
            ISqlConnectionFactory sqlConnectionFactory,
            ICommandsExecutor commandsExecutor
            )
        {
            this._sqlConnectionFactory = sqlConnectionFactory;
            this._commandsExecutor = commandsExecutor;
        }

        public async Task<Unit> Handle(ProcessInternalCommandsCommand request, CancellationToken cancellationToken)
        {
            const string getCommandsSql = "Select "
                             + "[Command].[Id], "
                             + "[Command].[Type], "
                             + "[Command].[Data] "
                             + "From [app].[InternalCommands] as [Command]"
                             + "Where [Command].[ProcessedDate] is NULL";

            var connection = _sqlConnectionFactory.GetOpenConnection();

            var commands = await connection.QueryAsync<CommandsDto>(getCommandsSql);

            var commandsList = commands.AsList();
            
            foreach(var command in commandsList)
            {
                Type commandType = Assemblies.Application.GetType(command.Type);
                dynamic commandToProcess = JsonConvert.DeserializeObject(command.Data, commandType);
                await this._commandsExecutor.Execute(commandToProcess);
            }

            return Unit.Value;
        }

        private class CommandsDto
        {
            public Guid Id { get; set; }
            public string Type { get; set; }
            public string Data { get; set; }
        }
    }
}
