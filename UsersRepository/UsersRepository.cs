using Enteties;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly API_shopContext _apiShopContext;
        public UsersRepository(API_shopContext _apiShop)
        {
            _apiShopContext = _apiShop;
        }
        public async Task<User> AddUser(User user)
        {
            await _apiShopContext.Users.AddAsync(user);
            await _apiShopContext.SaveChangesAsync();
            return user;
        }


        public async Task<User?> Login(UpdateUser value)
        {
            User? user = await _apiShopContext.Users
                .FirstOrDefaultAsync(u => u.Email == value.Email && u.Password == value.Password);

            return user;
        }

        public async Task UpdateUser(int id, User userToUpdate) 
        {
            User? existingUser = await _apiShopContext.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (existingUser != null)
            {
                existingUser.Email = userToUpdate.Email;
                existingUser.Password = userToUpdate.Password;
                existingUser.FirstName = userToUpdate.FirstName;
                existingUser.LastName = userToUpdate.LastName;

                // _apiShopContext.Entry(existingUser).CurrentValues.SetValues(userToUpdate);

                await _apiShopContext.SaveChangesAsync();
            }
        }


    }
}
