using BankingApp.Data;
using BankingApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "BankUser,SuperAdmin")]
    public class ClientsController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public ClientsController(AppDbContext ctx) { _ctx = ctx; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _ctx.Clients.Include(c => c.Beneficiaries).ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var c = await _ctx.Clients.Include(c => c.Employees).FirstOrDefaultAsync(x => x.ClientId == id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Client client)
        {
            _ctx.Clients.Add(client);
            await _ctx.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = client.ClientId }, client);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Client client)
        {
            if (id != client.ClientId) return BadRequest();
            _ctx.Entry(client).State = EntityState.Modified;
            await _ctx.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _ctx.Clients.FindAsync(id);
            if (client == null) return NotFound();
            _ctx.Clients.Remove(client);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }
    }
}
