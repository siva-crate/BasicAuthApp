using BasicAuthApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BasicAuthApp.Repositories
{
    public interface IUserRepository
    {
        Task<User?> ValidateUser(string userName, string password);
        Task<IEnumerable<User>> GetAllUsers();
        Task<User?> GetUserById(int id);
        Task<User> AddUser(User user);
        Task<User> UpdateUser(User user);
        Task DeleteUser(int id);
    }
}