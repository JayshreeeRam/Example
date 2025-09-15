using BankingApp.Models;

namespace BankingApp.Services
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}
