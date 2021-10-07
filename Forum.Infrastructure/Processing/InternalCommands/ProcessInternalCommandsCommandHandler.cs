using Dapper;
using Forum.Application.Configuration.Commands;
using Forum.Application.Configuration.Data;
using MediatR;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Processing.InternalCommands
{
    internal class ProcessInternalCommandsCommandHandler : ICommandHandler<ProcessInternalCommandsCommand, Unit>
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public ProcessInternalCommandsCommandHandler(
            ISqlConnectionFactory sqlConnectionFactory
            )
        {
            this._sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<Unit> Handle(ProcessInternalCommandsCommand request, CancellationToken cancellationToken)
        {
            const string sql = "Select "
                             + "[Command].[Type], "
                             + "[Command].[Data] "
                             + "From [app].[InternalCommands] as [Command]"
                             + "Where [Command].[ProcessedDate] is NULL";

            var connection = _sqlConnectionFactory.GetOpenConnection();

            var commands = await connection.QueryAsync<CommandsDto>(sql);

            var commandsList = commands.AsList();
            
            foreach(var command in commandsList)
            {
                Type commandType = Assemblies.Application.GetType(command.Type);
                dynamic commandToProcess = JsonConvert.DeserializeObject(command.Data, commandType);
                await CommandsExecutor.Execute(commandToProcess);
            }

            return Unit.Value;
        }

        private class CommandsDto
        {
            public string Type { get; set; }
            public string Data { get; set; }
        }
    }
}
