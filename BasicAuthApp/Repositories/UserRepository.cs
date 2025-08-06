using BasicAuthApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BasicAuthApp.Repositories
{
    public class UserRepository : IUserRepository
    {
        // Hardcoded list of users
        private static readonly List<User> _users = new()
        {
            new User { Id = 1, UserName = "admin", Password = "admin" },
            new User { Id = 2, UserName = "user", Password = "user" },
            new User {Id =3,UserName="shiva",Password="shiva@123"}
        };

        private static int _nextId = 4;

        public async Task<User?> ValidateUser(string userName, string password)
        {
            await Task.Delay(100);
            var user = _users.FirstOrDefault(u => u.UserName == userName && u.Password == password);
            return user;
        }

        public async Task<IEnumerable<User>> GetAllUsers()
        {
            //return Task.FromResult<IEnumerable<User>>(_users);
            return _users.ToList();
        }

        public async Task<User?> GetUserById(int id)
        {
            await Task.Delay(100);
            var user = _users.FirstOrDefault(u => u.Id == id);
            //return Task.FromResult(user);
            return user;

        }

        public async Task<User> AddUser(User user)
        {
            await Task.Delay(100);
            if (_users.Any(u => u.Id == user.Id))
            {
                throw new Exception("User already exists with the given Id");
            }
            //user.Id = _nextId++;
            _users.Add(user);
            return user;
        }

        public async Task<User> UpdateUser(User user)
        {
            await Task.Delay(100);
            var existing = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existing != null)
            {
                existing.UserName = user.UserName;
                existing.Password = user.Password;
            }
            return existing ?? user;
        }

        public async Task DeleteUser(int id)
        {
            await Task.Delay(100);
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _users.Remove(user);
            }
        }
    }
}