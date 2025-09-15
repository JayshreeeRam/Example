using BankingApp.Data;
using BankingApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "ClientUser,BankUser")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public EmployeesController(AppDbContext ctx) { _ctx = ctx; }

        [HttpGet("client/{clientId}")]
        public async Task<IActionResult> GetForClient(int clientId)
        {
            var list = await _ctx.Employees.Where(e => e.ClientId == clientId).ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Employee e)
        {
            _ctx.Employees.Add(e);
            await _ctx.SaveChangesAsync();
            return CreatedAtAction(null, new { id = e.EmployeeId }, e);
        }
    }
}
