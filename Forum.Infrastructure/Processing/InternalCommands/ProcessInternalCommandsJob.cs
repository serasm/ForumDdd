using Quartz;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Processing.InternalCommands
{
    internal class ProcessInternalCommandsJob : IJob
    {
        private readonly ICommandsExecutor _commandsExecutor;

        public ProcessInternalCommandsJob(
            ICommandsExecutor commandsExecutor
            )
        {
            this._commandsExecutor = commandsExecutor;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await this._commandsExecutor.Execute(new ProcessInternalCommandsCommand());
        }
    }
}
