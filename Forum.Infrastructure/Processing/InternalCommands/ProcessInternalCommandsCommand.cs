using Forum.Application.Configuration.Commands;
using MediatR;

namespace Forum.Infrastructure.Processing.InternalCommands
{
    internal class ProcessInternalCommandsCommand : CommandBase<Unit>, IRecurringCommand
    {
    }
}
