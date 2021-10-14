using Quartz;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Processing.ExternalServicesCommands
{
    internal class ProcessExternalServicesCommandsJob : IJob
    {
        private readonly ICommandsExecutor _commandsExecutor;

        public ProcessExternalServicesCommandsJob(
            ICommandsExecutor commandsExecutor
            )
        {
            this._commandsExecutor = commandsExecutor;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await this._commandsExecutor.Execute(new ProcessExternalServiceCommand());
        }
    }
}
