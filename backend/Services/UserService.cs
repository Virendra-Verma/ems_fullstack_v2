using BCrypt.Net;
using Ems.Backend.Data;
using Ems.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Ems.Backend.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        public UserService(AppDbContext db) { _db = db; }

        public async Task<User> Authenticate(string username, string password)
        {
            var user = await _db.Users.SingleOrDefaultAsync(u => u.Username == username);
            if (user == null) return null;
            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) return null;
            return user;
        }

        public async Task<User> Create(string username, string password, string role)
        {
            var exists = await _db.Users.AnyAsync(u => u.Username == username);
            if (exists) return null;
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var user = new User { Username = username, PasswordHash = hash, Role = role };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }
    }
}
