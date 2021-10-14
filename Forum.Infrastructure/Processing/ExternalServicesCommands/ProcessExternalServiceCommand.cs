using Forum.Application.Configuration.Commands;
using MediatR;

namespace Forum.Infrastructure.Processing.ExternalServicesCommands
{
    public class ProcessExternalServiceCommand : CommandBase<Unit>, IRecurringCommand
    {
    }
}
