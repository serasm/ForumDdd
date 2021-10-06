using Forum.Domain.Shared.Database;
using Forum.Infrastructure.Database;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Domain
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly UsersContext _usersContext;

        public UnitOfWork(
            UsersContext usersContext
            )
        {
            this._usersContext = usersContext;
        }

        public async Task<int> CommitAsync(CancellationToken token = default(CancellationToken))
        {
            return await this._usersContext.SaveChangesAsync(token);
        }
    }
}
