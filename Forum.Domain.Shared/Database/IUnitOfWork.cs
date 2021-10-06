using System.Threading;
using System.Threading.Tasks;

namespace Forum.Domain.Shared.Database
{
    public interface IUnitOfWork
    {
        Task<int> CommitAsync(CancellationToken token);
    }
}
