using BankingApp.Models;
using BankingApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _svc;
        public UsersController(IUserService svc) { _svc = svc; }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,BankUser")]
        public async Task<IActionResult> GetAll()
        {
            var r = await _svc.GetAllAsync();
            return Ok(r);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var u = await _svc.GetByIdAsync(id);
            if (u == null) return NotFound();
            return Ok(u);
        }
    }
}
