
using Enteties;
using Repositories;

namespace Services
{
    public class UsersService : IUsersService
    {
        IUsersRepository _usersRepository;
        IPasswordServices _passwordServices;

        public UsersService(IUsersRepository usersRepository, IPasswordServices passwordServices) 
        {
            _usersRepository = usersRepository;
            _passwordServices = passwordServices;
        }
        public async Task<User?> AddNewUser(User user)
        {
            if (_passwordServices.GetStrength(user.Password).Strength <= 2)
                return null;
            return await _usersRepository.AddUser(user);
        }

        public async Task<User?> Login(UpdateUser user)
        {
            return await _usersRepository.login(user);
        }

        public async Task<bool> UpdateUser(int id, User userToUpdate)
        {
            if (_passwordServices.GetStrength(userToUpdate.Password).Strength <= 2)
            {
                return false;
            }
            await _usersRepository.UpdateUser(id, userToUpdate);
            return true;

        }
    }
}
