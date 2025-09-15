using BankingApp.Models;
using System.Threading.Tasks;

namespace BankingApp.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);
    }
}
