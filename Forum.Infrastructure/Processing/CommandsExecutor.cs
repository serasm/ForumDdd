using Forum.Application.Configuration.Commands;
using MediatR;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Processing
{
    public static class CommandsExecutor
    {
        public static async Task Execute(ICommand command)
        {
            using(var scope = CompositionRoot.BeginLifetimeScope())
            {
                var mediator = (IMediator)scope.ServiceProvider.GetService(typeof(IMediator));
                await mediator.Send(command);
            }
        }

        public static async Task<TResult> Execute<TResult>(ICommand<TResult> command)
        {
            using (var scope = CompositionRoot.BeginLifetimeScope())
            {
                var mediator = (IMediator)scope.ServiceProvider.GetService(typeof(IMediator));
                return await mediator.Send(command);
            }
        }
    }
}
