using Dapper;
using Forum.Application.Configuration.Commands;
using Forum.Application.Configuration.Data;
using Forum.Application.Configuration.Processing;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Processing
{
    public class CommandsScheduler : ICommandsScheduler
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public CommandsScheduler(
            ISqlConnectionFactory sqlConnectionFactory
            )
        {
            this._sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task EnqueueAsync<T>(ICommand<T> command)
        {
            const string sql = "Insert into [app].[InternalCommands] ([Id], [EnqueueDate], [Type], [Data]) Values "
                             + "(@Id, @EnqueueDate, @Type, @Data)";

            var connection = this._sqlConnectionFactory.GetOpenConnection();

            await connection.ExecuteAsync(sql, new
            {
                command.Id,
                EnqueueDate = DateTime.Now,
                Type = command.GetType().FullName,
                Data = JsonConvert.SerializeObject(command)
            });
        }
    }
}
