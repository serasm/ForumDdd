using Forum.Domain.User;
using Forum.Infrastructure.Database;
using Forum.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Domain.Users
{
    public class UsersRepository : IUserRepository
    {
        private readonly UsersContext _usersContext;

        public UsersRepository(
            UsersContext usersContext
            )
        {
            this._usersContext = usersContext ?? throw new ArgumentNullException(nameof(usersContext));
        }

        public async Task AddAsync(User user)
        {
            await this._usersContext.Users.AddAsync(user);
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await this._usersContext.Users
                .IncludePaths(
                    UsersEntityTypeConfiguration.Credentials
                )
                .IncludePaths(
                    UsersEntityTypeConfiguration.Details,
                    UsersEntityTypeConfiguration.Address
                )
                .IncludePaths(
                    UsersEntityTypeConfiguration.Details,
                    UsersEntityTypeConfiguration.IdentificationData
                )
                .SingleOrDefaultAsync(x => x.Id == id);
        }

        public async Task<User> GetByUniqueIdAsync(Guid uniqueId)
        {
            return await this._usersContext.Users
                .IncludePaths(
                    UsersEntityTypeConfiguration.Credentials
                )
                .IncludePaths(
                    UsersEntityTypeConfiguration.Details,
                    UsersEntityTypeConfiguration.Address
                )
                .IncludePaths(
                    UsersEntityTypeConfiguration.Details,
                    UsersEntityTypeConfiguration.IdentificationData
                )
                .SingleOrDefaultAsync(x => x.UniqueId == uniqueId);
        }
    }
}
