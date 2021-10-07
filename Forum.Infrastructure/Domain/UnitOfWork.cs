using Forum.Domain.Shared.Database;
using Forum.Infrastructure.Database;
using Forum.Infrastructure.Processing;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Domain
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly UsersContext _usersContext;
        private readonly IDomainEventsDispatcher _domainEventsDispatcher;

        public UnitOfWork(
            UsersContext usersContext,
            IDomainEventsDispatcher domainEventsDispatcher
            )
        {
            this._usersContext = usersContext;
            this._domainEventsDispatcher = domainEventsDispatcher;
        }

        public async Task<int> CommitAsync(CancellationToken token = default(CancellationToken))
        {
            await this._domainEventsDispatcher.DispatchEventsAsync();
            return await this._usersContext.SaveChangesAsync(token);
        }
    }
}
