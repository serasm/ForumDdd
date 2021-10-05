using System.Threading.Tasks;

namespace Forum.Domain.User
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync();
        Task AddAsync(User user);
    }
}
