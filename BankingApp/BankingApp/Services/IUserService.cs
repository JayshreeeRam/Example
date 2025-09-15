using BankingApp.Models;

namespace BankingApp.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User> RegisterAsync(User user, string password);
        Task<User?> AuthenticateAsync(string username, string password);
    }
}
