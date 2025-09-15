using BankingApp.Models;
using BankingApp.Services;
using System.Threading.Tasks;

namespace BankingApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _userService;
        private readonly IJwtTokenService _jwt;

        public AuthService(IUserService userService, IJwtTokenService jwt)
        {
            _userService = userService;
            _jwt = jwt;
        }

        public async Task<(User? user, string? token)> LoginAsync(string username, string password)
        {
            var user = await _userService.AuthenticateAsync(username, password);
            if (user == null) return (null, null);

            var token = _jwt.GenerateToken(user);
            return (user, token);
        }
    }
}
