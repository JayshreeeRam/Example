using BankingApp.Models;
using BankingApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAuthService _authService;

        public AuthController(IUserService userService, IAuthService authService)
        {
            _userService = userService;
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            var u = new User
            {
                Username = req.Username,
                Email = req.Email,
                Role = req.Role ?? "ClientUser"
            };
            var created = await _userService.RegisterAsync(u, req.Password);
            return Ok(new { message = "registered", userId = created.UserId });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var (user, token) = await _authService.LoginAsync(req.Username, req.Password);
            if (user == null) return Unauthorized(new { message = "Invalid credentials" });
            return Ok(new { token, userId = user.UserId, username = user.Username, role = user.Role });
        }

        public record RegisterRequest(string Username, string Password, string? Email, string? Role);
        public record LoginRequest(string Username, string Password);
    }
}
