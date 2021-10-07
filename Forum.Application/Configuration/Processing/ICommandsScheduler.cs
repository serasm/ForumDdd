using Forum.Application.Configuration.Commands;
using System.Threading.Tasks;

namespace Forum.Application.Configuration.Processing
{
    public interface ICommandsScheduler
    {
        Task EnqueueAsync<T>(ICommand<T> command);
    }
}
