using BankingApp.Models;
using System.Threading.Tasks;

namespace BankingApp.Services
{
    public interface IAuthService
    {
        Task<(User? user, string? token)> LoginAsync(string username, string password);
    }
}
