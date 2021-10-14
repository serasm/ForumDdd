using Autofac;
using Forum.Application.Configuration.Commands;
using MediatR;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Processing
{
    internal class CommandsExecutor : ICommandsExecutor
    {
        private ICompositionRoot _compositionRoot;

        public CommandsExecutor(
            ICompositionRoot compositionRoot
            )
        {
            this._compositionRoot = compositionRoot;
        }

        public async Task Execute(ICommand command)
        {
            using (var scope = this._compositionRoot.BeginLifetimeScope())
            {
                var mediator = scope.Resolve<IMediator>();
                await mediator.Send(command);
            }
        }

        public async Task<TResult> Execute<TResult>(ICommand<TResult> command)
        {
            using (var scope = this._compositionRoot.BeginLifetimeScope())
            {
                var mediator = scope.Resolve<IMediator>();
                return await mediator.Send(command);
            }
        }
    }

    internal interface ICommandsExecutor
    {
        Task Execute(ICommand command);
        Task<TResult> Execute<TResult>(ICommand<TResult> command);
    }
}
