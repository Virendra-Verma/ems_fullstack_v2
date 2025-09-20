using Ems.Backend.Models;

namespace Ems.Backend.Services
{
    public interface IUserService
    {
        Task<User> Authenticate(string username, string password);
        Task<User> Create(string username, string password, string role);
    }
}
