using Enteties;

namespace Repositories
{
    public interface IUsersRepository
    {
        Task<User> AddUser(User user);
        Task<User?> login(UpdateUser value);
        Task UpdateUser(int id, User userToUpdate);
    }
}