using System;
using System.Threading.Tasks;

namespace Forum.Domain.User
{
    public interface IUsersRepository
    {
        Task<User> GetByIdAsync(int id);
        Task<User> GetByUniqueIdAsync(Guid uniqueId);
        Task AddAsync(User user);
    }
}
